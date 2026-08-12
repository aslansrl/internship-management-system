using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using TaskBoard.Web.Authentication;
using TaskBoard.Web.Data;
using TaskBoard.Web.ErrorHandling;
using TaskBoard.Web.Health;
using TaskBoard.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var problemDetails = new ValidationProblemDetails(context.ModelState)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Doğrulama hatası.",
            Detail = "Gönderilen alanları kontrol edin.",
            Instance = context.HttpContext.Request.Path
        };
        problemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;

        var result = new BadRequestObjectResult(problemDetails);
        result.ContentTypes.Add("application/problem+json");
        return result;
    };
});
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Instance ??= context.HttpContext.Request.Path;
        context.ProblemDetails.Extensions.TryAdd(
            "traceId",
            context.HttpContext.TraceIdentifier);
    };
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services
    .AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database");
builder.Services.Configure<DemoUserOptions>(
    builder.Configuration.GetSection(DemoUserOptions.SectionName));
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "TaskBoard.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Login/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(4);
        options.SlidingExpiration = true;
        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = context =>
            {
                if (context.Request.Path.StartsWithSegments("/api"))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/problem+json";

                    return context.Response.WriteAsJsonAsync(new ProblemDetails
                    {
                        Status = StatusCodes.Status401Unauthorized,
                        Title = "Giriş gerekli.",
                        Detail = "Bu işlemi yapmak için giriş yapmalısınız.",
                        Instance = context.Request.Path,
                        Extensions =
                        {
                            ["traceId"] = context.HttpContext.TraceIdentifier
                        }
                    });
                }

                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = context =>
            {
                if (context.Request.Path.StartsWithSegments("/api"))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/problem+json";

                    return context.Response.WriteAsJsonAsync(new ProblemDetails
                    {
                        Status = StatusCodes.Status403Forbidden,
                        Title = "Yetki reddedildi.",
                        Detail = "Bu işlem için gerekli role sahip değilsiniz.",
                        Instance = context.Request.Path,
                        Extensions =
                        {
                            ["traceId"] = context.HttpContext.TraceIdentifier
                        }
                    });
                }

                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddDbContext<TaskBoardDbContext>(options =>
{
    string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "DefaultConnection bağlantı dizesi appsettings.json içinde bulunamadı.");

    options.UseSqlite(connectionString);
});
builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

string sourceFrontendPath = Path.GetFullPath(
    Path.Combine(app.Environment.ContentRootPath, "..", "..", "FRONTEND"));
string publishedFrontendPath = Path.Combine(
    app.Environment.WebRootPath ?? Path.Combine(app.Environment.ContentRootPath, "wwwroot"),
    "FRONTEND");
string frontendPath = Directory.Exists(sourceFrontendPath)
    ? sourceFrontendPath
    : publishedFrontendPath;

if (!Directory.Exists(frontendPath))
{
    throw new DirectoryNotFoundException(
        $"FRONTEND klasörü bulunamadı. Kontrol edilen yollar: " +
        $"{sourceFrontendPath}, {publishedFrontendPath}");
}

using (IServiceScope scope = app.Services.CreateScope())
{
    TaskBoardDbContext dbContext =
        scope.ServiceProvider.GetRequiredService<TaskBoardDbContext>();

    await dbContext.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(dbContext);
}

app.UseExceptionHandler();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// FRONTEND klasörü ayrı bir Live Server yerine ASP.NET Core tarafından
// aynı 5500 portunda sunulur. Görev panelinin dosyaları giriş yapılmadan
// indirilemesin diye fiziksel dosya sunucusundan önce oturum kontrol edilir.
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/FRONTEND") &&
        context.User.Identity?.IsAuthenticated != true)
    {
        string returnUrl = string.Concat(
            context.Request.PathBase,
            context.Request.Path,
            context.Request.QueryString);

        string loginUrl = $"/Login?returnUrl={Uri.EscapeDataString(returnUrl)}";
        context.Response.Redirect(loginUrl);
        return;
    }

    await next();
});

app.UseFileServer(new FileServerOptions
{
    FileProvider = new PhysicalFileProvider(frontendPath),
    RequestPath = "/FRONTEND",
    EnableDefaultFiles = true
});

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = HealthCheckResponseWriter.WriteAsync
}).AllowAnonymous();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

public partial class Program
{
}
