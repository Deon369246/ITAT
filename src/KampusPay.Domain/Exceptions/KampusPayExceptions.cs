namespace KampusPay.Domain.Exceptions;

public abstract class KampusPayException : Exception
{
    public int StatusCode { get; }
    public string ErrorCode { get; }

    protected KampusPayException(string errorCode, string message, int statusCode)
        : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }
}

public sealed class UnauthorizedException : KampusPayException
{
    public UnauthorizedException(string message)
        : base("UNAUTHORIZED", message, 401) { }
}

public sealed class ForbiddenException : KampusPayException
{
    public ForbiddenException(string message)
        : base("FORBIDDEN", message, 403) { }
}

public sealed class NotFoundException : KampusPayException
{
    public NotFoundException(string message)
        : base("NOT_FOUND", message, 404) { }
}

public sealed class DomainValidationException : KampusPayException
{
    public DomainValidationException(string message)
        : base("VALIDATION_ERROR", message, 400) { }
}

public sealed class InsufficientBalanceException : KampusPayException
{
    public InsufficientBalanceException(string message)
        : base("INSUFFICIENT_BALANCE", message, 400) { }
}

public sealed class ConflictException : KampusPayException
{
    public ConflictException(string message)
        : base("CONFLICT", message, 409) { }
}
