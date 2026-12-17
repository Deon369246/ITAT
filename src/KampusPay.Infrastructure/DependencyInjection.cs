using KampusPay.Application.Interfaces;
using KampusPay.Application.Services;
using KampusPay.Infrastructure.Concurrency;
using KampusPay.Infrastructure.Persistence;
using KampusPay.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KampusPay.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=kampuspay.db;Default Timeout=10";

        services.Configure<JwtOptions>(opts =>
        {
            var section = configuration.GetSection(JwtOptions.SectionName);
            opts.Issuer = section["Issuer"] ?? opts.Issuer;
            opts.Audience = section["Audience"] ?? opts.Audience;
            opts.SigningKey = section["SigningKey"] ?? string.Empty;
            if (int.TryParse(section["ExpirationMinutes"], out var expMinutes) && expMinutes > 0)
            {
                opts.ExpirationMinutes = expMinutes;
            }
        });

        services.Configure<SeedOptions>(opts =>
        {
            var section = configuration.GetSection(SeedOptions.SectionName);
            opts.AdminPassword = section["AdminPassword"] ?? string.Empty;
            opts.StudentPassword = section["StudentPassword"] ?? string.Empty;
        });

        services.AddDbContext<KampusPayDbContext>(options =>
            options.UseSqlite(connectionString, sqlite =>
            {
                sqlite.MigrationsAssembly(typeof(KampusPayDbContext).Assembly.FullName);
            }));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<KampusPayDbContext>());
        services.AddSingleton<IPasswordHasher, PasswordHasherService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IIdempotencyKeyLockProvider, InMemoryIdempotencyKeyLockProvider>();
        services.AddScoped<ITransferFailureHook, NoOpTransferFailureHook>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IWalletService, WalletService>();
        services.AddScoped<IAdminService, AdminService>();

        return services;
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KampusPayDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var seedOptions = scope.ServiceProvider.GetRequiredService<IOptions<SeedOptions>>().Value;

        await db.Database.MigrateAsync(cancellationToken);

        // Enable WAL mode & foreign keys for SQLite reliability under concurrent access
        if (db.Database.IsSqlite())
        {
            await db.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;", cancellationToken);
            await db.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys=ON;", cancellationToken);
            await db.Database.ExecuteSqlRawAsync("PRAGMA busy_timeout=5000;", cancellationToken);
        }

        await DbSeeder.SeedAsync(db, passwordHasher, seedOptions, cancellationToken);
    }
}
