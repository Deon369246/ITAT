namespace KampusPay.Shared.Constants;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Student = "Student";
}

public static class TransactionTypes
{
    public const string TopUp = "TopUp";
    public const string Transfer = "Transfer";
}

public static class HeaderNames
{
    public const string IdempotencyKey = "Idempotency-Key";
    public const string IdempotencyReplayed = "X-Idempotency-Replayed";
}
