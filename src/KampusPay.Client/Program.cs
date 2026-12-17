using System.Net.Http.Json;
using KampusPay.Client;
using KampusPay.Client.Auth;
using KampusPay.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Load optional local demo account configuration (gitignored in repo, included in ZIP)
var demoAccounts = new List<DemoAccountPreset>();
try
{
    using var hostHttp = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
    using var localConfigResp = await hostHttp.GetAsync("appsettings.Local.json");
    if (localConfigResp.IsSuccessStatusCode)
    {
        var localConfig = await localConfigResp.Content.ReadFromJsonAsync<LocalClientConfig>();
        if (localConfig?.DemoAccounts is { Count: > 0 })
        {
            demoAccounts = localConfig.DemoAccounts;
        }
    }
}
catch
{
    // Local config is optional when cloned directly from Git without secrets
}

var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5150";

builder.Services.AddSingleton(new DemoAccountCatalog(demoAccounts));
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<TokenStorageService>();
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthStateProvider>());
builder.Services.AddTransient<AuthHeaderHandler>();

builder.Services
    .AddHttpClient<KampusPayApiClient>(client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/");
        client.Timeout = TimeSpan.FromSeconds(30);
    })
    .AddHttpMessageHandler<AuthHeaderHandler>();

await builder.Build().RunAsync();
