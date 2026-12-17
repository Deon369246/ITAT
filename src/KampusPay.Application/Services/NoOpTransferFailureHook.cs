using KampusPay.Application.Interfaces;

namespace KampusPay.Application.Services;

public sealed class NoOpTransferFailureHook : ITransferFailureHook
{
    public Task OnAfterSenderDebitedAsync(
        Guid senderUserId,
        Guid receiverUserId,
        decimal amount,
        CancellationToken cancellationToken = default) => Task.CompletedTask;
}
