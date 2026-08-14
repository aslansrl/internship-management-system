namespace TaskBoard.Web.Authentication;

public sealed class IdentitySeedOptions
{
    public const string SectionName = "IdentitySeed";

    public bool Enabled { get; set; }

    public SeedUserOptions Admin { get; set; } = new();
}

public sealed class SeedUserOptions
{
    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
