using System.Net.Http.Json;
using KampusPay.Shared.Constants;
using KampusPay.Shared.DTOs;

namespace KampusPay.Client.Services;

public sealed record ApiCallResult<T>(
    bool IsSuccess,
    T? Data,
    string? ErrorMessage,
    int StatusCode,
    bool IsIdempotencyReplayed = false);

public sealed class KampusPayApiClient
{
    private readonly HttpClient _http;

    public KampusPayApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiCallResult<LoginResponse>> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", request);
            return await ReadResultAsync<LoginResponse>(response);
        }
        catch (Exception ex)
        {
            return new ApiCallResult<LoginResponse>(false, null, $"Gagal menghubungi server API: {ex.Message}", 0);
        }
    }

    public async Task<ApiCallResult<UserProfileDto>> GetProfileAsync()
    {
        try
        {
            var response = await _http.GetAsync("api/wallet/profile");
            return await ReadResultAsync<UserProfileDto>(response);
        }
        catch (Exception ex)
        {
            return new ApiCallResult<UserProfileDto>(false, null, $"Gagal memuat profil: {ex.Message}", 0);
        }
    }

    public async Task<ApiCallResult<List<RecipientUserDto>>> GetRecipientsAsync()
    {
        try
        {
            var response = await _http.GetAsync("api/wallet/recipients");
            return await ReadResultAsync<List<RecipientUserDto>>(response);
        }
        catch (Exception ex)
        {
            return new ApiCallResult<List<RecipientUserDto>>(false, null, $"Gagal memuat daftar penerima: {ex.Message}", 0);
        }
    }

    public async Task<ApiCallResult<List<TransactionDto>>> GetUserTransactionsAsync()
    {
        try
        {
            var response = await _http.GetAsync("api/wallet/transactions");
            return await ReadResultAsync<List<TransactionDto>>(response);
        }
        catch (Exception ex)
        {
            return new ApiCallResult<List<TransactionDto>>(false, null, $"Gagal memuat riwayat transaksi: {ex.Message}", 0);
        }
    }

    public async Task<ApiCallResult<TransferResponse>> TransferAsync(TransferRequest request, string idempotencyKey)
    {
        try
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, "api/wallet/transfer")
            {
                Content = JsonContent.Create(request)
            };
            message.Headers.Add(HeaderNames.IdempotencyKey, idempotencyKey);

            var response = await _http.SendAsync(message);
            return await ReadResultAsync<TransferResponse>(response);
        }
        catch (Exception ex)
        {
            return new ApiCallResult<TransferResponse>(false, null, $"Gagal mengirim transfer: {ex.Message}", 0);
        }
    }

    public async Task<ApiCallResult<TopUpResponse>> TopUpAsync(TopUpRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/admin/topup", request);
            return await ReadResultAsync<TopUpResponse>(response);
        }
        catch (Exception ex)
        {
            return new ApiCallResult<TopUpResponse>(false, null, $"Gagal memproses top up: {ex.Message}", 0);
        }
    }

    public async Task<ApiCallResult<List<TransactionDto>>> GetAllTransactionsAsync()
    {
        try
        {
            var response = await _http.GetAsync("api/admin/transactions");
            return await ReadResultAsync<List<TransactionDto>>(response);
        }
        catch (Exception ex)
        {
            return new ApiCallResult<List<TransactionDto>>(false, null, $"Gagal memuat transaksi sistem: {ex.Message}", 0);
        }
    }

    public async Task<ApiCallResult<List<UserProfileDto>>> GetAllUsersAsync()
    {
        try
        {
            var response = await _http.GetAsync("api/admin/users");
            return await ReadResultAsync<List<UserProfileDto>>(response);
        }
        catch (Exception ex)
        {
            return new ApiCallResult<List<UserProfileDto>>(false, null, $"Gagal memuat daftar akun: {ex.Message}", 0);
        }
    }

    private static async Task<ApiCallResult<T>> ReadResultAsync<T>(HttpResponseMessage response)
    {
        var replayed = response.Headers.TryGetValues(HeaderNames.IdempotencyReplayed, out var values) &&
                       string.Equals(values.FirstOrDefault(), "true", StringComparison.OrdinalIgnoreCase);

        if (response.IsSuccessStatusCode)
        {
            var data = await response.Content.ReadFromJsonAsync<T>();
            return new ApiCallResult<T>(true, data, null, (int)response.StatusCode, replayed);
        }

        string message = $"Permintaan gagal (HTTP {(int)response.StatusCode}).";
        try
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
            if (!string.IsNullOrWhiteSpace(error?.Message))
            {
                message = error.Message;
            }
        }
        catch
        {
            // Keep default HTTP message if body isn't ApiErrorResponse
        }

        return new ApiCallResult<T>(false, default, message, (int)response.StatusCode, replayed);
    }
}
