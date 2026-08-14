using Microsoft.AspNetCore.Identity;

namespace TaskBoard.Web.Models;

public sealed class ApplicationUser : IdentityUser
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
