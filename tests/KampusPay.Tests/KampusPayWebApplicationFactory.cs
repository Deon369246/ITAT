using System.Net.Http.Headers;
using System.Net.Http.Json;
using KampusPay.Application.Interfaces;
using KampusPay.Infrastructure.Persistence;
using KampusPay.Shared.DTOs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace KampusPay.Tests;

public sealed class KampusPayWebApplicationFactory : WebApplicationFactory<Program>, IDisposable
{
    private readonly string _dbFilePath;
    private readonly ITransferFailureHook? _customFailureHook;

    // Ephemeral per-factory test credentials generated at runtime (no static secrets committed)
    public string TestJwtSigningKey { get; } = $"ephemeral-test-key-{Guid.NewGuid():N}-{Guid.NewGuid():N}";
    public string TestAdminPassword { get; } = $"adm-{Guid.NewGuid():N}";
    public string TestStudentPassword { get; } = $"std-{Guid.NewGuid():N}";

    public KampusPayWebApplicationFactory(ITransferFailureHook? customFailureHook = null)
    {
        _customFailureHook = customFailureHook;
        _dbFilePath = Path.Combine(Path.GetTempPath(), $"kampuspay-test-{Guid.NewGuid():N}.db");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_dbFilePath};Default Timeout=10");
        builder.UseSetting("Jwt:SigningKey", TestJwtSigningKey);
        builder.UseSetting("SeedData:AdminPassword", TestAdminPassword);
        builder.UseSetting("SeedData:StudentPassword", TestStudentPassword);
        builder.UseSetting("RateLimiting:PermitLimitPerMinute", "1000");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<KampusPayDbContext>>();
            services.AddDbContext<KampusPayDbContext>(options =>
                options.UseSqlite($"Data Source={_dbFilePath};Default Timeout=10", sqlite =>
                {
                    sqlite.MigrationsAssembly(typeof(KampusPayDbContext).Assembly.FullName);
                }));

            if (_customFailureHook is not null)
            {
                services.RemoveAll<ITransferFailureHook>();
                services.AddSingleton(_customFailureHook);
            }
        });
    }

    public async Task<string> LoginAndGetTokenAsync(HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = email,
            Password = password
        });

        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(login);
        Assert.False(string.IsNullOrWhiteSpace(login!.Token));
        return login.Token;
    }

    public Task<HttpClient> CreateStudentClientAsync(string email)
        => CreateAuthenticatedClientAsync(email, TestStudentPassword);

    public Task<HttpClient> CreateAdminClientAsync()
        => CreateAuthenticatedClientAsync("admin@kampuspay.ac.id", TestAdminPassword);

    public async Task<HttpClient> CreateAuthenticatedClientAsync(string email, string password)
    {
        var client = CreateClient();
        var token = await LoginAndGetTokenAsync(client, email, password);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task<T> ExecuteDbAsync<T>(Func<KampusPayDbContext, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KampusPayDbContext>();
        return await action(db);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            TryDelete(_dbFilePath);
            TryDelete(_dbFilePath + "-wal");
            TryDelete(_dbFilePath + "-shm");
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // Ignore transient file lock cleanup issues in temp folder
        }
    }
}
