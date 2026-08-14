using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskBoard.Web.Models;

namespace TaskBoard.Web.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/auth")]
public sealed class AuthApiController(
    SignInManager<ApplicationUser> signInManager) : ControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Me()
    {
        string role = User.IsInRole("Admin") ? "Admin" : "User";

        return Ok(new
        {
            username = User.Identity?.Name ?? string.Empty,
            role,
            canDelete = User.IsInRole("Admin")
        });
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();

        return NoContent();
    }
}
