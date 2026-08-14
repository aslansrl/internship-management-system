using Microsoft.AspNetCore.Identity;
using TaskBoard.Web.Authentication;
using TaskBoard.Web.Models;

namespace TaskBoard.Web.Data;

public static class IdentitySeeder
{
    private static readonly string[] RequiredRoles = ["Admin", "User"];

    public static async Task SeedAsync(
        IServiceProvider serviceProvider,
        IdentitySeedOptions options)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        ILogger logger = serviceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("IdentitySeeder");

        foreach (string role in RequiredRoles)
        {
            if (await roleManager.RoleExistsAsync(role))
            {
                continue;
            }

            IdentityResult roleResult = await roleManager.CreateAsync(
                new IdentityRole(role));
            EnsureSucceeded(roleResult, $"{role} rolü oluşturulamadı");
        }

        if (!options.Enabled)
        {
            logger.LogInformation("Identity geliştirme kullanıcıları devre dışı.");
            return;
        }

        await EnsureUserAsync(userManager, options.Admin, "Admin");
        logger.LogInformation("Identity geliştirme Admin kullanıcısı doğrulandı.");
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        SeedUserOptions options,
        string role)
    {
        if (string.IsNullOrWhiteSpace(options.Username) ||
            string.IsNullOrWhiteSpace(options.Password))
        {
            throw new InvalidOperationException(
                $"IdentitySeed:{role} kullanıcı adı ve parolası zorunludur.");
        }

        string username = options.Username.Trim();
        ApplicationUser? user = await userManager.FindByNameAsync(username);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = username,
                CreatedAt = DateTime.UtcNow
            };

            IdentityResult createResult = await userManager.CreateAsync(
                user,
                options.Password);
            EnsureSucceeded(createResult, $"{role} kullanıcısı oluşturulamadı");
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            IdentityResult roleResult = await userManager.AddToRoleAsync(user, role);
            EnsureSucceeded(roleResult, $"{role} rolü kullanıcıya atanamadı");
        }
    }

    private static void EnsureSucceeded(IdentityResult result, string message)
    {
        if (result.Succeeded)
        {
            return;
        }

        string errorCodes = string.Join(", ", result.Errors.Select(error => error.Code));
        throw new InvalidOperationException($"{message}. Hata kodları: {errorCodes}");
    }
}
