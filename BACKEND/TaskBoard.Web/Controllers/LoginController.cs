using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TaskBoard.Web.Authentication;
using TaskBoard.Web.ViewModels;

namespace TaskBoard.Web.Controllers;

public sealed class LoginController(
    IOptions<DemoUserOptions> demoUserOptions,
    IConfiguration configuration) : Controller
{
    [AllowAnonymous]
    [HttpGet("/Login")]
    public IActionResult Index(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToSafeUrl(returnUrl);
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost("/Login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        DemoUser? demoUser = demoUserOptions.Value.Users.FirstOrDefault(user =>
            string.Equals(user.Username, model.Username.Trim(), StringComparison.OrdinalIgnoreCase) &&
            string.Equals(user.Password, model.Password, StringComparison.Ordinal));

        if (demoUser is null)
        {
            ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
            return View(model);
        }

        Claim[] claims =
        [
            new(ClaimTypes.NameIdentifier, demoUser.Username),
            new(ClaimTypes.Name, demoUser.Username),
            new(ClaimTypes.Role, demoUser.Role)
        ];

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(4)
            });

        return RedirectToSafeUrl(model.ReturnUrl);
    }

    [Authorize]
    [HttpPost("/Login/Logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction(nameof(Index));
    }

    [AllowAnonymous]
    [HttpGet("/Login/AccessDenied")]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    private IActionResult RedirectToSafeUrl(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        string frontendUrl = configuration["Frontend:BaseUrl"]
            ?? "http://localhost:5500/FRONTEND/";

        if (IsAllowedFrontendUrl(returnUrl, frontendUrl))
        {
            return Redirect(returnUrl!);
        }

        return Redirect(frontendUrl);
    }

    private static bool IsAllowedFrontendUrl(string? returnUrl, string frontendUrl)
    {
        if (!Uri.TryCreate(returnUrl, UriKind.Absolute, out Uri? returnUri) ||
            !Uri.TryCreate(frontendUrl, UriKind.Absolute, out Uri? frontendUri))
        {
            return false;
        }

        return string.Equals(
            returnUri.GetLeftPart(UriPartial.Authority),
            frontendUri.GetLeftPart(UriPartial.Authority),
            StringComparison.OrdinalIgnoreCase);
    }
}
