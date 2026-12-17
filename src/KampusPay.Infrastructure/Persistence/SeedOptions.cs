namespace KampusPay.Infrastructure.Persistence;

public sealed class SeedOptions
{
    public const string SectionName = "SeedData";

    /// <summary>
    /// Supplied via gitignored appsettings.Local.json or environment variable SeedData__AdminPassword.
    /// </summary>
    public string AdminPassword { get; set; } = string.Empty;

    /// <summary>
    /// Supplied via gitignored appsettings.Local.json or environment variable SeedData__StudentPassword.
    /// </summary>
    public string StudentPassword { get; set; } = string.Empty;
}
