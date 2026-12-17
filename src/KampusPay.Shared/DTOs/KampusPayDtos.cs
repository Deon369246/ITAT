using System.ComponentModel.DataAnnotations;

namespace KampusPay.Shared.DTOs;

public sealed class LoginRequest
{
    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    public string Password { get; set; } = string.Empty;
}

public sealed class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public UserProfileDto User { get; set; } = new();
}

public sealed class UserProfileDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}

public sealed class RecipientUserDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public sealed class TransferRequest
{
    [Required(ErrorMessage = "Email penerima wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email penerima tidak valid.")]
    public string ReceiverEmail { get; set; } = string.Empty;

    [Range(100, 100_000_000, ErrorMessage = "Nominal transfer harus antara Rp 100 hingga Rp 100.000.000.")]
    public decimal Amount { get; set; }

    [StringLength(200, ErrorMessage = "Catatan maksimal 200 karakter.")]
    public string? Description { get; set; }
}

public sealed class TransferResponse
{
    public Guid TransactionId { get; set; }
    public string TxNumber { get; set; } = string.Empty;
    public Guid SenderUserId { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public Guid ReceiverUserId { get; set; }
    public string ReceiverEmail { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal RemainingBalance { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string IdempotencyKey { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public string Message { get; set; } = string.Empty;
}

public sealed class TopUpRequest
{
    [Required(ErrorMessage = "Email mahasiswa wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email mahasiswa tidak valid.")]
    public string TargetEmail { get; set; } = string.Empty;

    [Range(1000, 100_000_000, ErrorMessage = "Nominal top up harus antara Rp 1.000 hingga Rp 100.000.000.")]
    public decimal Amount { get; set; }

    [StringLength(200, ErrorMessage = "Catatan maksimal 200 karakter.")]
    public string? Description { get; set; }
}

public sealed class TopUpResponse
{
    public Guid TransactionId { get; set; }
    public string TxNumber { get; set; } = string.Empty;
    public Guid ReceiverUserId { get; set; }
    public string ReceiverEmail { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal NewBalance { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string Message { get; set; } = string.Empty;
}

public sealed class TransactionDto
{
    public Guid Id { get; set; }
    public string TxNumber { get; set; } = string.Empty;
    public Guid? SenderUserId { get; set; }
    public string? SenderEmail { get; set; }
    public string? SenderName { get; set; }
    public Guid ReceiverUserId { get; set; }
    public string ReceiverEmail { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class ApiErrorResponse
{
    public string Error { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int StatusCode { get; set; }
}
