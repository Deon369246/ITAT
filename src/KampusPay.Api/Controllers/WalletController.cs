using System.Security.Claims;
using KampusPay.Application.Interfaces;
using KampusPay.Domain.Exceptions;
using KampusPay.Shared.Constants;
using KampusPay.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KampusPay.Api.Controllers;

[ApiController]
[Route("api/wallet")]
[Authorize]
public sealed class WalletController : ControllerBase
{
    private readonly IWalletService _walletService;

    public WalletController(IWalletService walletService)
    {
        _walletService = walletService;
    }

    [HttpGet("profile")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UserProfileDto>> GetProfile(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var profile = await _walletService.GetProfileAsync(userId, cancellationToken);
        return Ok(profile);
    }

    [HttpGet("recipients")]
    [ProducesResponseType(typeof(IReadOnlyList<RecipientUserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RecipientUserDto>>> GetRecipients(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var recipients = await _walletService.GetRecipientsAsync(userId, cancellationToken);
        return Ok(recipients);
    }

    [HttpGet("transactions")]
    [ProducesResponseType(typeof(IReadOnlyList<TransactionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TransactionDto>>> GetTransactions(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var transactions = await _walletService.GetUserTransactionsAsync(userId, cancellationToken);
        return Ok(transactions);
    }

    [HttpPost("transfer")]
    [ProducesResponseType(typeof(TransferResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TransferResponse>> Transfer(
        [FromBody] TransferRequest request,
        [FromHeader(Name = HeaderNames.IdempotencyKey)] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var key = idempotencyKey ?? Request.Headers[HeaderNames.IdempotencyKey].ToString();
        var response = await _walletService.TransferAsync(userId, request, key, cancellationToken);
        return Ok(response);
    }

    private Guid GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(claim, out var userId))
        {
            throw new UnauthorizedException("Token autentikasi tidak valid.");
        }

        return userId;
    }
}
