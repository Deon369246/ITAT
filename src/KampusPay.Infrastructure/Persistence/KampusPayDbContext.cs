using KampusPay.Application.Interfaces;
using KampusPay.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KampusPay.Infrastructure.Persistence;

public sealed class KampusPayDbContext : DbContext, IApplicationDbContext
{
    public KampusPayDbContext(DbContextOptions<KampusPayDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<IdempotencyLog> IdempotencyLogs => Set<IdempotencyLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users", table =>
            {
                table.HasCheckConstraint("CK_Users_Balance_NonNegative", "\"Balance\" >= 0");
            });

            entity.HasKey(u => u.Id);

            entity.Property(u => u.FullName)
                .HasColumnType("VARCHAR(100)")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(u => u.Email)
                .HasColumnType("VARCHAR(100)")
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .HasColumnType("VARCHAR(255)")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(u => u.Role)
                .HasColumnType("VARCHAR(20)")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(u => u.Balance)
                .HasColumnType("DECIMAL(18,2)")
                .HasPrecision(18, 2)
                .IsRequired();
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("Transactions", table =>
            {
                table.HasCheckConstraint("CK_Transactions_Amount_Positive", "\"Amount\" > 0");
            });

            entity.HasKey(t => t.Id);

            entity.Property(t => t.TxNumber)
                .HasColumnType("VARCHAR(50)")
                .HasMaxLength(50)
                .IsRequired();

            entity.HasIndex(t => t.TxNumber)
                .IsUnique();

            entity.Property(t => t.SenderUserId)
                .IsRequired(false);

            entity.Property(t => t.ReceiverUserId)
                .IsRequired();

            entity.Property(t => t.Amount)
                .HasColumnType("DECIMAL(18,2)")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(t => t.Type)
                .HasColumnType("VARCHAR(20)")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(t => t.Description)
                .HasColumnType("VARCHAR(200)")
                .HasMaxLength(200)
                .IsRequired(false);

            entity.Property(t => t.CreatedAt)
                .HasColumnType("DATETIME")
                .IsRequired();

            entity.HasOne(t => t.SenderUser)
                .WithMany(u => u.SentTransactions)
                .HasForeignKey(t => t.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.ReceiverUser)
                .WithMany(u => u.ReceivedTransactions)
                .HasForeignKey(t => t.ReceiverUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(t => t.CreatedAt);
        });

        modelBuilder.Entity<IdempotencyLog>(entity =>
        {
            entity.ToTable("IdempotencyLogs");

            entity.HasKey(l => l.IdempotencyKey);

            entity.Property(l => l.IdempotencyKey)
                .HasColumnType("VARCHAR(100)")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(l => l.UserId)
                .IsRequired();

            entity.Property(l => l.ResponseBody)
                .HasColumnType("TEXT")
                .IsRequired();

            entity.Property(l => l.StatusCode)
                .HasColumnType("INT")
                .IsRequired();

            entity.Property(l => l.CreatedAt)
                .HasColumnType("DATETIME")
                .IsRequired();

            entity.HasOne(l => l.User)
                .WithMany(u => u.IdempotencyLogs)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(l => l.UserId);
        });
    }
}
