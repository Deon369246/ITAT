using System.Text.Json;
using KampusPay.Shared.DTOs;
using Microsoft.JSInterop;

namespace KampusPay.Client.Services;

public sealed class TokenStorageService
{
    private const string TokenKey = "kampuspay.jwt";
    private const string UserKey = "kampuspay.user";

    private readonly IJSRuntime _js;

    public TokenStorageService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task SaveSessionAsync(LoginResponse login)
    {
        await _js.InvokeVoidAsync("localStorage.setItem", TokenKey, login.Token);
        await _js.InvokeVoidAsync("localStorage.setItem", UserKey, JsonSerializer.Serialize(login.User));
    }

    public async Task<string?> GetTokenAsync()
    {
        return await _js.InvokeAsync<string?>("localStorage.getItem", TokenKey);
    }

    public async Task<UserProfileDto?> GetCachedUserAsync()
    {
        var json = await _js.InvokeAsync<string?>("localStorage.getItem", UserKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<UserProfileDto>(json);
        }
        catch
        {
            return null;
        }
    }

    public async Task ClearSessionAsync()
    {
        await _js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        await _js.InvokeVoidAsync("localStorage.removeItem", UserKey);
    }
}
