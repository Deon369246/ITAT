using System.Net;
using System.Net.Http.Json;
using KampusPay.Shared.Constants;
using KampusPay.Shared.DTOs;

namespace KampusPay.Tests;

public sealed class AuthAndWalletFlowTests
{
    [Fact]
    public async Task Auth_InvalidPassword_ReturnsUnauthorized()
    {
        using var factory = new KampusPayWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "budi@mahasiswa.ac.id",
            Password = "WrongPassword!"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Wallet_UnauthenticatedProfileRequest_ReturnsUnauthorized()
    {
        using var factory = new KampusPayWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/wallet/profile");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Rbac_StudentCallingAdminEndpoints_ReturnsForbidden()
    {
        using var factory = new KampusPayWebApplicationFactory();
        using var studentClient = await factory.CreateStudentClientAsync("budi@mahasiswa.ac.id");

        var txResponse = await studentClient.GetAsync("/api/admin/transactions");
        Assert.Equal(HttpStatusCode.Forbidden, txResponse.StatusCode);

        var topUpResponse = await studentClient.PostAsJsonAsync("/api/admin/topup", new TopUpRequest
        {
            TargetEmail = "budi@mahasiswa.ac.id",
            Amount = 50_000m
        });
        Assert.Equal(HttpStatusCode.Forbidden, topUpResponse.StatusCode);
    }

    [Fact]
    public async Task Admin_TopUpAndRecapTransactions_UpdatesStudentBalanceAndAppearsInHistory()
    {
        using var factory = new KampusPayWebApplicationFactory();
        using var adminClient = await factory.CreateAdminClientAsync();
        using var sitiClient = await factory.CreateStudentClientAsync("siti@mahasiswa.ac.id");

        var topUpRes = await adminClient.PostAsJsonAsync("/api/admin/topup", new TopUpRequest
        {
            TargetEmail = "siti@mahasiswa.ac.id",
            Amount = 50_000m,
            Description = "Top Up Loket Kemahasiswaan"
        });

        Assert.Equal(HttpStatusCode.OK, topUpRes.StatusCode);
        var topUpDto = await topUpRes.Content.ReadFromJsonAsync<TopUpResponse>();
        Assert.NotNull(topUpDto);
        Assert.Equal(125_000m, topUpDto!.NewBalance);
        Assert.Equal(TransactionTypes.TopUp, topUpDto.Type);

        // Student sees updated balance and transaction
        var profile = await sitiClient.GetFromJsonAsync<UserProfileDto>("/api/wallet/profile");
        Assert.NotNull(profile);
        Assert.Equal(125_000m, profile!.Balance);

        var studentTxs = await sitiClient.GetFromJsonAsync<List<TransactionDto>>("/api/wallet/transactions");
        Assert.NotNull(studentTxs);
        Assert.Contains(studentTxs!, t => t.TxNumber == topUpDto.TxNumber);

        // Admin sees all system transactions including the new TopUp
        var allTxs = await adminClient.GetFromJsonAsync<List<TransactionDto>>("/api/admin/transactions");
        Assert.NotNull(allTxs);
        Assert.Contains(allTxs!, t => t.TxNumber == topUpDto.TxNumber);
    }
}
