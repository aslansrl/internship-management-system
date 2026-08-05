namespace TaskBoard.Web.Authentication;

public sealed class DemoUserOptions
{
    public const string SectionName = "DemoUsers";

    public List<DemoUser> Users { get; set; } = [];
}

public sealed class DemoUser
{
    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;
}
