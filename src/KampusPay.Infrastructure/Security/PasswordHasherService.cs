using KampusPay.Application.Interfaces;
using KampusPay.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace KampusPay.Infrastructure.Security;

public sealed class PasswordHasherService : IPasswordHasher
{
    private readonly PasswordHasher<User> _inner = new();

    public string HashPassword(User user, string password)
        => _inner.HashPassword(user, password);

    public bool VerifyPassword(User user, string hashedPassword, string providedPassword)
    {
        var result = _inner.VerifyHashedPassword(user, hashedPassword, providedPassword);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
