using System.Net;
using System.Net.Http.Json;
using KampusPay.Infrastructure.Persistence;
using KampusPay.Shared.Constants;
using KampusPay.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace KampusPay.Tests;

public sealed class IdempotencyTests
{
    [Fact]
    public async Task Transfer_TwoConcurrentRequestsWithSameIdempotencyKey_DeductsBalanceOnlyOnceAndReturnsIdenticalResponse()
    {
        using var factory = new KampusPayWebApplicationFactory();
        using var client1 = await factory.CreateStudentClientAsync("budi@mahasiswa.ac.id");
        using var client2 = await factory.CreateStudentClientAsync("budi@mahasiswa.ac.id");

        var initialTxCount = await factory.ExecuteDbAsync(db => db.Transactions.CountAsync());
        var idempotencyKey = Guid.NewGuid().ToString();

        var payload = new TransferRequest
        {
            ReceiverEmail = "siti@mahasiswa.ac.id",
            Amount = 20_000m,
            Description = "Bayar Ayam Geprek Kantin (Simulasi Klik 2x)"
        };

        Task<HttpResponseMessage> SendTransferAsync(HttpClient client)
        {
            var req = new HttpRequestMessage(HttpMethod.Post, "/api/wallet/transfer")
            {
                Content = JsonContent.Create(payload)
            };
            req.Headers.Add(HeaderNames.IdempotencyKey, idempotencyKey);
            return client.SendAsync(req);
        }

        // Fire 2 parallel requests simultaneously using the exact same Idempotency-Key
        var responses = await Task.WhenAll(SendTransferAsync(client1), SendTransferAsync(client2));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));

        var body1 = await responses[0].Content.ReadFromJsonAsync<TransferResponse>();
        var body2 = await responses[1].Content.ReadFromJsonAsync<TransferResponse>();

        Assert.NotNull(body1);
        Assert.NotNull(body2);
        Assert.Equal(body1!.TransactionId, body2!.TransactionId);
        Assert.Equal(body1.TxNumber, body2.TxNumber);
        Assert.Equal(130_000m, body1.RemainingBalance);
        Assert.Equal(130_000m, body2.RemainingBalance);

        // Exactly one request executed fresh and one was replayed from IdempotencyLogs
        var replayedFlags = responses
            .Select(r => r.Headers.TryGetValues(HeaderNames.IdempotencyReplayed, out var vals) ? vals.FirstOrDefault() : null)
            .OrderBy(v => v)
            .ToArray();
        Assert.Equal(new[] { "false", "true" }, replayedFlags);

        // Verify database state: balance deducted ONCE, 1 transaction added, 1 idempotency log stored
        var (budiBalance, sitiBalance, finalTxCount, idempotencyLogCount) = await factory.ExecuteDbAsync(async db =>
        {
            var budi = await db.Users.AsNoTracking().SingleAsync(u => u.Id == DbSeeder.BudiId);
            var siti = await db.Users.AsNoTracking().SingleAsync(u => u.Id == DbSeeder.SitiId);
            var txCount = await db.Transactions.CountAsync();
            var logCount = await db.IdempotencyLogs.CountAsync(l => l.IdempotencyKey == idempotencyKey);
            return (budi.Balance, siti.Balance, txCount, logCount);
        });

        Assert.Equal(130_000m, budiBalance);
        Assert.Equal(95_000m, sitiBalance);
        Assert.Equal(initialTxCount + 1, finalTxCount);
        Assert.Equal(1, idempotencyLogCount);
    }

    [Fact]
    public async Task Transfer_SequentialRetryWithSameIdempotencyKey_ReplaysCachedResponseWithoutDoubleDeduction()
    {
        using var factory = new KampusPayWebApplicationFactory();
        using var client = await factory.CreateStudentClientAsync("budi@mahasiswa.ac.id");

        var key = Guid.NewGuid().ToString();
        var requestBody = new TransferRequest
        {
            ReceiverEmail = "siti@mahasiswa.ac.id",
            Amount = 15_000m,
            Description = "Kopi Susu Kantin"
        };

        using var req1 = new HttpRequestMessage(HttpMethod.Post, "/api/wallet/transfer")
        {
            Content = JsonContent.Create(requestBody)
        };
        req1.Headers.Add(HeaderNames.IdempotencyKey, key);
        var res1 = await client.SendAsync(req1);

        using var req2 = new HttpRequestMessage(HttpMethod.Post, "/api/wallet/transfer")
        {
            Content = JsonContent.Create(requestBody)
        };
        req2.Headers.Add(HeaderNames.IdempotencyKey, key);
        var res2 = await client.SendAsync(req2);

        Assert.Equal(HttpStatusCode.OK, res1.StatusCode);
        Assert.Equal(HttpStatusCode.OK, res2.StatusCode);
        Assert.Equal("false", res1.Headers.GetValues(HeaderNames.IdempotencyReplayed).Single());
        Assert.Equal("true", res2.Headers.GetValues(HeaderNames.IdempotencyReplayed).Single());

        var dto1 = await res1.Content.ReadFromJsonAsync<TransferResponse>();
        var dto2 = await res2.Content.ReadFromJsonAsync<TransferResponse>();
        Assert.Equal(dto1!.TxNumber, dto2!.TxNumber);

        var budiBalance = await factory.ExecuteDbAsync(async db =>
            (await db.Users.AsNoTracking().SingleAsync(u => u.Id == DbSeeder.BudiId)).Balance);
        Assert.Equal(135_000m, budiBalance);
    }

    [Fact]
    public async Task Transfer_MissingIdempotencyKeyHeader_ReturnsBadRequest()
    {
        using var factory = new KampusPayWebApplicationFactory();
        using var client = await factory.CreateStudentClientAsync("budi@mahasiswa.ac.id");

        var res = await client.PostAsJsonAsync("/api/wallet/transfer", new TransferRequest
        {
            ReceiverEmail = "siti@mahasiswa.ac.id",
            Amount = 10_000m
        });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var error = await res.Content.ReadFromJsonAsync<ApiErrorResponse>();
        Assert.NotNull(error);
        Assert.Equal("MISSING_IDEMPOTENCY_KEY", error!.Error);
    }

    [Fact]
    public async Task Transfer_DifferentIdempotencyKeys_ProcessesBothTransfersSeparately()
    {
        using var factory = new KampusPayWebApplicationFactory();
        using var client = await factory.CreateStudentClientAsync("budi@mahasiswa.ac.id");

        for (var i = 0; i < 2; i++)
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, "/api/wallet/transfer")
            {
                Content = JsonContent.Create(new TransferRequest
                {
                    ReceiverEmail = "siti@mahasiswa.ac.id",
                    Amount = 10_000m,
                    Description = $"Transfer #{i + 1}"
                })
            };
            req.Headers.Add(HeaderNames.IdempotencyKey, Guid.NewGuid().ToString());
            var res = await client.SendAsync(req);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        }

        var budiBalance = await factory.ExecuteDbAsync(async db =>
            (await db.Users.AsNoTracking().SingleAsync(u => u.Id == DbSeeder.BudiId)).Balance);
        Assert.Equal(130_000m, budiBalance);
    }

    [Fact]
    public async Task Transfer_SameIdempotencyKeyUsedByAnotherUser_ReturnsConflict()
    {
        using var factory = new KampusPayWebApplicationFactory();
        using var budiClient = await factory.CreateStudentClientAsync("budi@mahasiswa.ac.id");
        using var sitiClient = await factory.CreateStudentClientAsync("siti@mahasiswa.ac.id");

        var sharedKey = Guid.NewGuid().ToString();

        using var req1 = new HttpRequestMessage(HttpMethod.Post, "/api/wallet/transfer")
        {
            Content = JsonContent.Create(new TransferRequest
            {
                ReceiverEmail = "siti@mahasiswa.ac.id",
                Amount = 5_000m
            })
        };
        req1.Headers.Add(HeaderNames.IdempotencyKey, sharedKey);
        var res1 = await budiClient.SendAsync(req1);
        Assert.Equal(HttpStatusCode.OK, res1.StatusCode);

        using var req2 = new HttpRequestMessage(HttpMethod.Post, "/api/wallet/transfer")
        {
            Content = JsonContent.Create(new TransferRequest
            {
                ReceiverEmail = "budi@mahasiswa.ac.id",
                Amount = 5_000m
            })
        };
        req2.Headers.Add(HeaderNames.IdempotencyKey, sharedKey);
        var res2 = await sitiClient.SendAsync(req2);
        Assert.Equal(HttpStatusCode.Conflict, res2.StatusCode);
    }
}
