using KampusPay.Shared.DTOs;

namespace KampusPay.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}

public interface IWalletService
{
    Task<UserProfileDto> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RecipientUserDto>> GetRecipientsAsync(Guid currentUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TransactionDto>> GetUserTransactionsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<TransferResponse> TransferAsync(
        Guid senderUserId,
        TransferRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken = default);
}

public interface IAdminService
{
    Task<TopUpResponse> TopUpAsync(TopUpRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TransactionDto>> GetAllTransactionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserProfileDto>> GetAllUsersAsync(CancellationToken cancellationToken = default);
}
