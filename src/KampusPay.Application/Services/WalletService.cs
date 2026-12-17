using System.Text.Json;
using KampusPay.Application.Interfaces;
using KampusPay.Domain.Entities;
using KampusPay.Domain.Exceptions;
using KampusPay.Shared.Constants;
using KampusPay.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace KampusPay.Application.Services;

public sealed class WalletService : IWalletService
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IApplicationDbContext _db;
    private readonly ITransferFailureHook _failureHook;

    public WalletService(IApplicationDbContext db, ITransferFailureHook failureHook)
    {
        _db = db;
        _failureHook = failureHook;
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new NotFoundException("Akun pengguna tidak ditemukan.");

        return new UserProfileDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            Balance = user.Balance
        };
    }

    public async Task<IReadOnlyList<RecipientUserDto>> GetRecipientsAsync(Guid currentUserId, CancellationToken cancellationToken = default)
    {
        return await _db.Users
            .AsNoTracking()
            .Where(u => u.Id != currentUserId && u.Role == Roles.Student)
            .OrderBy(u => u.FullName)
            .Select(u => new RecipientUserDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TransactionDto>> GetUserTransactionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _db.Transactions
            .AsNoTracking()
            .Where(t => t.SenderUserId == userId || t.ReceiverUserId == userId)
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

    public async Task<TransferResponse> TransferAsync(
        Guid senderUserId,
        TransferRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            throw new DomainValidationException("Header Idempotency-Key wajib disertakan.");
        }

        if (request.Amount <= 0)
        {
            throw new DomainValidationException("Nominal transfer harus lebih besar dari 0.");
        }

        var normalizedReceiverEmail = request.ReceiverEmail.Trim().ToLowerInvariant();
        var trimmedKey = idempotencyKey.Trim();

        await using var dbTransaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var existingLog = await _db.IdempotencyLogs
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.IdempotencyKey == trimmedKey, cancellationToken);

            if (existingLog is not null)
            {
                if (existingLog.UserId != senderUserId)
                {
                    throw new ConflictException("Idempotency-Key sudah digunakan oleh pengguna lain.");
                }

                await dbTransaction.RollbackAsync(CancellationToken.None);
                var cached = JsonSerializer.Deserialize<TransferResponse>(existingLog.ResponseBody, SerializerOptions);
                if (cached is not null)
                {
                    return cached;
                }
            }

            var sender = await _db.Users
                .FirstOrDefaultAsync(u => u.Id == senderUserId, cancellationToken)
                ?? throw new NotFoundException("Akun pengirim tidak ditemukan.");

            var receiver = await _db.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedReceiverEmail, cancellationToken)
                ?? throw new NotFoundException($"Akun penerima '{request.ReceiverEmail}' tidak ditemukan.");

            if (sender.Id == receiver.Id)
            {
                throw new DomainValidationException("Tidak dapat melakukan transfer ke akun sendiri.");
            }

            if (sender.Balance < request.Amount)
            {
                throw new InsufficientBalanceException(
                    $"Saldo tidak mencukupi. Saldo saat ini Rp {sender.Balance:N0}, nominal transfer Rp {request.Amount:N0}.");
            }

            // Step 1: Debit sender inside the active DB transaction
            sender.Balance -= request.Amount;
            await _db.SaveChangesAsync(cancellationToken);

            // Hook for deterministic failure injection in atomic rollback tests
            await _failureHook.OnAfterSenderDebitedAsync(sender.Id, receiver.Id, request.Amount, cancellationToken);

            // Step 2: Credit receiver, record transaction, and persist idempotency log atomically
            receiver.Balance += request.Amount;

            var nowUtc = DateTime.UtcNow;
            var tx = new Transaction
            {
                Id = Guid.NewGuid(),
                TxNumber = GenerateTxNumber("TRF", nowUtc),
                SenderUserId = sender.Id,
                ReceiverUserId = receiver.Id,
                Amount = request.Amount,
                Type = TransactionTypes.Transfer,
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? "Pembayaran / Transfer KampusPay"
                    : request.Description.Trim(),
                CreatedAt = nowUtc
            };

            var response = new TransferResponse
            {
                TransactionId = tx.Id,
                TxNumber = tx.TxNumber,
                SenderUserId = sender.Id,
                SenderEmail = sender.Email,
                ReceiverUserId = receiver.Id,
                ReceiverEmail = receiver.Email,
                Amount = tx.Amount,
                RemainingBalance = sender.Balance,
                Type = tx.Type,
                Description = tx.Description,
                IdempotencyKey = trimmedKey,
                CreatedAtUtc = nowUtc,
                Message = "Transfer berhasil diproses."
            };

            var idempotencyLog = new IdempotencyLog
            {
                IdempotencyKey = trimmedKey,
                UserId = sender.Id,
                ResponseBody = JsonSerializer.Serialize(response, SerializerOptions),
                StatusCode = 200,
                CreatedAt = nowUtc
            };

            _db.Transactions.Add(tx);
            _db.IdempotencyLogs.Add(idempotencyLog);

            await _db.SaveChangesAsync(cancellationToken);
            await dbTransaction.CommitAsync(cancellationToken);

            return response;
        }
        catch
        {
            await dbTransaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private static string GenerateTxNumber(string prefix, DateTime utcNow)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        return $"{prefix}-{utcNow:yyyyMMddHHmmss}-{suffix}";
    }
}
