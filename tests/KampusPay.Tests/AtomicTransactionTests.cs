using System.Net;
using System.Net.Http.Json;
using KampusPay.Application.Interfaces;
using KampusPay.Infrastructure.Persistence;
using KampusPay.Shared.Constants;
using KampusPay.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace KampusPay.Tests;

public sealed class AtomicTransactionTests
{
    private sealed class ToggleableTransferFailureHook : ITransferFailureHook
    {
        public bool ShouldFail { get; set; } = true;

        public Task OnAfterSenderDebitedAsync(
            Guid senderUserId,
            Guid receiverUserId,
            decimal amount,
            CancellationToken cancellationToken = default)
        {
            if (ShouldFail)
            {
                throw new IOException("Simulasi koneksi database/jaringan terputus setelah saldo pengirim terpotong.");
            }

            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task Transfer_SimulatedFailureAfterSenderDebit_RollsBackEntireTransactionAndPreservesBalances()
    {
        var failureHook = new ToggleableTransferFailureHook { ShouldFail = true };
        using var factory = new KampusPayWebApplicationFactory(failureHook);
        using var client = await factory.CreateStudentClientAsync("budi@mahasiswa.ac.id");

        var initialTxCount = await factory.ExecuteDbAsync(db => db.Transactions.CountAsync());
        var idempotencyKey = Guid.NewGuid().ToString();

        using var failedReq = new HttpRequestMessage(HttpMethod.Post, "/api/wallet/transfer")
        {
            Content = JsonContent.Create(new TransferRequest
            {
                ReceiverEmail = "siti@mahasiswa.ac.id",
                Amount = 30_000m,
                Description = "Simulasi Error Tengah Jalan"
            })
        };
        failedReq.Headers.Add(HeaderNames.IdempotencyKey, idempotencyKey);

        var failedResponse = await client.SendAsync(failedReq);
        Assert.Equal(HttpStatusCode.InternalServerError, failedResponse.StatusCode);

        // Verify complete rollback: sender balance unchanged, receiver unchanged, 0 new tx, 0 idempotency log
        var (budiAfterFail, sitiAfterFail, txCountAfterFail, logCountAfterFail) = await factory.ExecuteDbAsync(async db =>
        {
            var budi = await db.Users.AsNoTracking().SingleAsync(u => u.Id == DbSeeder.BudiId);
            var siti = await db.Users.AsNoTracking().SingleAsync(u => u.Id == DbSeeder.SitiId);
            var txCount = await db.Transactions.CountAsync();
            var logCount = await db.IdempotencyLogs.CountAsync(l => l.IdempotencyKey == idempotencyKey);
            return (budi.Balance, siti.Balance, txCount, logCount);
        });

        Assert.Equal(150_000m, budiAfterFail);
        Assert.Equal(75_000m, sitiAfterFail);
        Assert.Equal(initialTxCount, txCountAfterFail);
        Assert.Equal(0, logCountAfterFail);

        // Once network recovers, retrying with the SAME Idempotency-Key succeeds cleanly
        failureHook.ShouldFail = false;

        using var retryReq = new HttpRequestMessage(HttpMethod.Post, "/api/wallet/transfer")
        {
            Content = JsonContent.Create(new TransferRequest
            {
                ReceiverEmail = "siti@mahasiswa.ac.id",
                Amount = 30_000m,
                Description = "Retry Setelah Koneksi Pulih"
            })
        };
        retryReq.Headers.Add(HeaderNames.IdempotencyKey, idempotencyKey);

        var retryResponse = await client.SendAsync(retryReq);
        Assert.Equal(HttpStatusCode.OK, retryResponse.StatusCode);

        var (budiAfterRetry, sitiAfterRetry) = await factory.ExecuteDbAsync(async db =>
        {
            var budi = await db.Users.AsNoTracking().SingleAsync(u => u.Id == DbSeeder.BudiId);
            var siti = await db.Users.AsNoTracking().SingleAsync(u => u.Id == DbSeeder.SitiId);
            return (budi.Balance, siti.Balance);
        });

        Assert.Equal(120_000m, budiAfterRetry);
        Assert.Equal(105_000m, sitiAfterRetry);
    }

    [Fact]
    public async Task Transfer_InsufficientBalance_ReturnsBadRequestAndDoesNotModifyBalances()
    {
        using var factory = new KampusPayWebApplicationFactory();
        using var client = await factory.CreateStudentClientAsync("siti@mahasiswa.ac.id");

        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/wallet/transfer")
        {
            Content = JsonContent.Create(new TransferRequest
            {
                ReceiverEmail = "budi@mahasiswa.ac.id",
                Amount = 500_000m,
                Description = "Nominal Melebihi Saldo"
            })
        };
        req.Headers.Add(HeaderNames.IdempotencyKey, Guid.NewGuid().ToString());

        var res = await client.SendAsync(req);
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);

        var error = await res.Content.ReadFromJsonAsync<ApiErrorResponse>();
        Assert.NotNull(error);
        Assert.Equal("INSUFFICIENT_BALANCE", error!.Error);

        var sitiBalance = await factory.ExecuteDbAsync(async db =>
            (await db.Users.AsNoTracking().SingleAsync(u => u.Id == DbSeeder.SitiId)).Balance);
        Assert.Equal(75_000m, sitiBalance);
    }

    [Fact]
    public async Task Database_NegativeBalanceUpdate_BlockedBySqlCheckConstraint()
    {
        using var factory = new KampusPayWebApplicationFactory();
        // Trigger startup migration & seed
        using var _ = factory.CreateClient();

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
        {
            await factory.ExecuteDbAsync(async db =>
            {
                var budi = await db.Users.SingleAsync(u => u.Id == DbSeeder.BudiId);
                budi.Balance = -1000m;
                return await db.SaveChangesAsync();
            });
        });
    }
}
