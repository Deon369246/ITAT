using KampusPay.Application.Interfaces;
using KampusPay.Domain.Entities;
using KampusPay.Shared.Constants;
using Microsoft.EntityFrameworkCore;

namespace KampusPay.Infrastructure.Persistence;

public static class DbSeeder
{
    public static readonly Guid AdminId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid BudiId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid SitiId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public static async Task SeedAsync(
        KampusPayDbContext db,
        IPasswordHasher passwordHasher,
        SeedOptions seedOptions,
        CancellationToken cancellationToken = default)
    {
        if (await db.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(seedOptions.AdminPassword) ||
            string.IsNullOrWhiteSpace(seedOptions.StudentPassword))
        {
            throw new InvalidOperationException(
                "SeedData:AdminPassword dan SeedData:StudentPassword belum dikonfigurasi. " +
                "Salin src/KampusPay.Api/appsettings.Local.example.json menjadi appsettings.Local.json " +
                "atau set environment variable SeedData__AdminPassword dan SeedData__StudentPassword.");
        }

        var admin = new User
        {
            Id = AdminId,
            FullName = "Admin Keuangan Kampus",
            Email = "admin@kampuspay.ac.id",
            Role = Roles.Admin,
            Balance = 0m
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, seedOptions.AdminPassword);

        var budi = new User
        {
            Id = BudiId,
            FullName = "Budi Santoso",
            Email = "budi@mahasiswa.ac.id",
            Role = Roles.Student,
            Balance = 150_000m
        };
        budi.PasswordHash = passwordHasher.HashPassword(budi, seedOptions.StudentPassword);

        var siti = new User
        {
            Id = SitiId,
            FullName = "Siti Aminah",
            Email = "siti@mahasiswa.ac.id",
            Role = Roles.Student,
            Balance = 75_000m
        };
        siti.PasswordHash = passwordHasher.HashPassword(siti, seedOptions.StudentPassword);

        var now = DateTime.UtcNow;

        var sampleTransactions = new[]
        {
            new Transaction
            {
                Id = Guid.Parse("aaaa1111-1111-1111-1111-111111111111"),
                TxNumber = "TOP-SEED-000001",
                SenderUserId = null,
                ReceiverUserId = BudiId,
                Amount = 175_000m,
                Type = TransactionTypes.TopUp,
                Description = "Top Up Saldo Awal Semester - Budi",
                CreatedAt = now.AddHours(-6)
            },
            new Transaction
            {
                Id = Guid.Parse("aaaa2222-2222-2222-2222-222222222222"),
                TxNumber = "TOP-SEED-000002",
                SenderUserId = null,
                ReceiverUserId = SitiId,
                Amount = 50_000m,
                Type = TransactionTypes.TopUp,
                Description = "Top Up Saldo Awal Semester - Siti",
                CreatedAt = now.AddHours(-5)
            },
            new Transaction
            {
                Id = Guid.Parse("aaaa3333-3333-3333-3333-333333333333"),
                TxNumber = "TRF-SEED-000003",
                SenderUserId = BudiId,
                ReceiverUserId = SitiId,
                Amount = 25_000m,
                Type = TransactionTypes.Transfer,
                Description = "Patungan Makan Siang Kantin Gedung B",
                CreatedAt = now.AddHours(-2)
            }
        };

        db.Users.AddRange(admin, budi, siti);
        db.Transactions.AddRange(sampleTransactions);

        await db.SaveChangesAsync(cancellationToken);
    }
}
