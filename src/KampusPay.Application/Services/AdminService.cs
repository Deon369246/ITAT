using KampusPay.Application.Interfaces;
using KampusPay.Domain.Entities;
using KampusPay.Domain.Exceptions;
using KampusPay.Shared.Constants;
using KampusPay.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace KampusPay.Application.Services;

public sealed class AdminService : IAdminService
{
    private readonly IApplicationDbContext _db;

    public AdminService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TopUpResponse> TopUpAsync(TopUpRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
        {
            throw new DomainValidationException("Nominal top up harus lebih besar dari 0.");
        }

        var normalizedEmail = request.TargetEmail.Trim().ToLowerInvariant();

        await using var dbTransaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var receiver = await _db.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken)
                ?? throw new NotFoundException($"Akun mahasiswa '{request.TargetEmail}' tidak ditemukan.");

            if (!string.Equals(receiver.Role, Roles.Student, StringComparison.OrdinalIgnoreCase))
            {
                throw new DomainValidationException("Top up hanya dapat dilakukan ke akun mahasiswa.");
            }

            receiver.Balance += request.Amount;

            var nowUtc = DateTime.UtcNow;
            var tx = new Transaction
            {
                Id = Guid.NewGuid(),
                TxNumber = $"TOP-{nowUtc:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
                SenderUserId = null,
                ReceiverUserId = receiver.Id,
                Amount = request.Amount,
                Type = TransactionTypes.TopUp,
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? "Top Up Saldo oleh Admin Kampus"
                    : request.Description.Trim(),
                CreatedAt = nowUtc
            };

            _db.Transactions.Add(tx);
            await _db.SaveChangesAsync(cancellationToken);
            await dbTransaction.CommitAsync(cancellationToken);

            return new TopUpResponse
            {
                TransactionId = tx.Id,
                TxNumber = tx.TxNumber,
                ReceiverUserId = receiver.Id,
                ReceiverEmail = receiver.Email,
                Amount = tx.Amount,
                NewBalance = receiver.Balance,
                Type = tx.Type,
                Description = tx.Description,
                CreatedAtUtc = nowUtc,
                Message = "Top up saldo berhasil diproses."
            };
        }
        catch
        {
            await dbTransaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<IReadOnlyList<TransactionDto>> GetAllTransactionsAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Transactions
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TransactionDto
            {
                Id = t.Id,
                TxNumber = t.TxNumber,
                SenderUserId = t.SenderUserId,
                SenderEmail = t.SenderUser != null ? t.SenderUser.Email : null,
                SenderName = t.SenderUser != null ? t.SenderUser.FullName : "Sistem / Admin",
                ReceiverUserId = t.ReceiverUserId,
                ReceiverEmail = t.ReceiverUser.Email,
                ReceiverName = t.ReceiverUser.FullName,
                Amount = t.Amount,
                Type = t.Type,
                Description = t.Description,
                CreatedAtUtc = t.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserProfileDto>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Users
            .AsNoTracking()
            .OrderBy(u => u.Role)
            .ThenBy(u => u.FullName)
            .Select(u => new UserProfileDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role,
                Balance = u.Balance
            })
            .ToListAsync(cancellationToken);
    }
}
