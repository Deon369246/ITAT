using System.Security.Claims;
using System.Text.Json;
using KampusPay.Client.Services;
using KampusPay.Shared.DTOs;
using Microsoft.AspNetCore.Components.Authorization;

namespace KampusPay.Client.Auth;

public sealed class CustomAuthStateProvider : AuthenticationStateProvider
{
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    private readonly TokenStorageService _tokenStorage;

    public CustomAuthStateProvider(TokenStorageService tokenStorage)
    {
        _tokenStorage = tokenStorage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _tokenStorage.GetTokenAsync();
        if (string.IsNullOrWhiteSpace(token))
        {
            return new AuthenticationState(Anonymous);
        }

        var claims = ParseClaimsFromJwt(token).ToList();
        var expClaim = claims.FirstOrDefault(c => c.Type == "exp")?.Value;
        if (long.TryParse(expClaim, out var expSeconds))
        {
            var expiryUtc = DateTimeOffset.FromUnixTimeSeconds(expSeconds);
            if (expiryUtc <= DateTimeOffset.UtcNow)
            {
                await _tokenStorage.ClearSessionAsync();
                return new AuthenticationState(Anonymous);
            }
        }

        var identity = new ClaimsIdentity(claims, "jwt");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    public async Task MarkUserAsAuthenticatedAsync(LoginResponse login)
    {
        await _tokenStorage.SaveSessionAsync(login);
        var claims = ParseClaimsFromJwt(login.Token);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt"));
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(principal)));
    }

    public async Task MarkUserAsLoggedOutAsync()
    {
        await _tokenStorage.ClearSessionAsync();
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(Anonymous)));
    }

    private static IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
    {
        var parts = jwt.Split('.');
        if (parts.Length < 2)
        {
            yield break;
        }

        var payloadBytes = ParseBase64WithoutPadding(parts[1]);
        var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(payloadBytes);
        if (keyValuePairs is null)
        {
            yield break;
        }

        foreach (var (key, value) in keyValuePairs)
        {
            var claimType = key switch
            {
                "role" or "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" => ClaimTypes.Role,
                "name" or "unique_name" or "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name" => ClaimTypes.Name,
                "email" or "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress" => ClaimTypes.Email,
                "nameid" or "sub" or "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier" => ClaimTypes.NameIdentifier,
                _ => key
            };

            if (value.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in value.EnumerateArray())
                {
                    yield return new Claim(claimType, item.ToString());
                }
            }
            else
            {
                yield return new Claim(claimType, value.ToString());
            }
        }
    }

    private static byte[] ParseBase64WithoutPadding(string base64)
    {
        var normalized = base64.Replace('-', '+').Replace('_', '/');
        normalized = (normalized.Length % 4) switch
        {
            2 => normalized + "==",
            3 => normalized + "=",
            _ => normalized
        };
        return Convert.FromBase64String(normalized);
    }
}
