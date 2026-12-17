namespace KampusPay.Domain.Entities;

public class Transaction
{
    public Guid Id { get; set; }
    public string TxNumber { get; set; } = string.Empty;
    public Guid? SenderUserId { get; set; }
    public Guid ReceiverUserId { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }

    public User? SenderUser { get; set; }
    public User ReceiverUser { get; set; } = null!;
}
