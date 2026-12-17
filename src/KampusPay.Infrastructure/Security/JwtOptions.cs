namespace KampusPay.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "KampusPay.Api";
    public string Audience { get; set; } = "KampusPay.Client";

    /// <summary>
    /// Must be supplied via gitignored appsettings.Local.json or environment variable Jwt__SigningKey.
    /// </summary>
    public string SigningKey { get; set; } = string.Empty;

    public int ExpirationMinutes { get; set; } = 120;
}
