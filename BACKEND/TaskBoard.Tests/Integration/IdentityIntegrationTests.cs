using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TaskBoard.Web.Models;
using Xunit;

namespace TaskBoard.Tests.Integration;

public sealed class IdentityIntegrationTests
{
    [Fact]
    public async Task IdentitySeeder_ShouldCreateHashedAdminAndRoles()
    {
        // Arrange
        using var factory = new TaskBoardWebApplicationFactory();
        using IServiceScope scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        // Act
        ApplicationUser? admin = await userManager.FindByNameAsync("admin");

        // Assert
        Assert.NotNull(admin);
        string adminPasswordHash = Assert.IsType<string>(admin!.PasswordHash);
        Assert.NotEqual("Admin123!", adminPasswordHash);
        Assert.True(await userManager.CheckPasswordAsync(admin, "Admin123!"));
        Assert.True(await userManager.IsInRoleAsync(admin, "Admin"));
        Assert.True(await roleManager.RoleExistsAsync("User"));
    }

    [Fact]
    public async Task UserManager_ShouldCreateHashedUserWithUserRole()
    {
        // Arrange
        using var factory = new TaskBoardWebApplicationFactory();
        using IServiceScope scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser
        {
            UserName = "integration.user",
            CreatedAt = DateTime.UtcNow
        };

        // Act
        IdentityResult createResult = await userManager.CreateAsync(
            user,
            "Secure123!");
        IdentityResult roleResult = await userManager.AddToRoleAsync(user, "User");

        // Assert
        Assert.True(createResult.Succeeded);
        Assert.True(roleResult.Succeeded);
        string passwordHash = Assert.IsType<string>(user.PasswordHash);
        Assert.DoesNotContain("Secure123!", passwordHash);
        Assert.True(await userManager.CheckPasswordAsync(user, "Secure123!"));
        Assert.True(await userManager.IsInRoleAsync(user, "User"));
    }

    [Fact]
    public async Task RegisterPage_ShouldBePublicAndContainProtectedForm()
    {
        // Arrange
        using var factory = new TaskBoardWebApplicationFactory();
        using HttpClient client = factory.CreateClient(
            new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        // Act
        HttpResponseMessage response = await client.GetAsync("/Register");
        string html = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Hesap Oluştur", html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("__RequestVerificationToken", html);
        Assert.Contains("autocomplete=\"new-password\"", html);
    }

    [Fact]
    public void IdentityOptions_ShouldEnforceStrongPasswordAndLockout()
    {
        // Arrange
        using var factory = new TaskBoardWebApplicationFactory();
        using IServiceScope scope = factory.Services.CreateScope();

        // Act
        IdentityOptions options = scope.ServiceProvider
            .GetRequiredService<IOptions<IdentityOptions>>()
            .Value;

        // Assert
        Assert.Equal(8, options.Password.RequiredLength);
        Assert.True(options.Password.RequireDigit);
        Assert.True(options.Password.RequireLowercase);
        Assert.True(options.Password.RequireUppercase);
        Assert.True(options.Password.RequireNonAlphanumeric);
        Assert.Equal(5, options.Lockout.MaxFailedAccessAttempts);
        Assert.Equal(TimeSpan.FromMinutes(5), options.Lockout.DefaultLockoutTimeSpan);
    }
}
