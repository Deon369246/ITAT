namespace KampusPay.Domain.Entities;

public class IdempotencyLog
{
    public string IdempotencyKey { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string ResponseBody { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
