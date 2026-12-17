namespace KampusPay.Client.Services;

public sealed class DemoAccountPreset
{
    public string Label { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public sealed class LocalClientConfig
{
    public List<DemoAccountPreset> DemoAccounts { get; set; } = new();
}

public sealed class DemoAccountCatalog
{
    public IReadOnlyList<DemoAccountPreset> Accounts { get; }

    public DemoAccountCatalog(IReadOnlyList<DemoAccountPreset> accounts)
    {
        Accounts = accounts;
    }
}
