using KampusPay.Application.Interfaces;
using KampusPay.Shared.Constants;
using KampusPay.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KampusPay.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = Roles.Admin)]
public sealed class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpPost("topup")]
    [ProducesResponseType(typeof(TopUpResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TopUpResponse>> TopUp(
        [FromBody] TopUpRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _adminService.TopUpAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpGet("transactions")]
    [ProducesResponseType(typeof(IReadOnlyList<TransactionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TransactionDto>>> GetAllTransactions(CancellationToken cancellationToken)
    {
        var transactions = await _adminService.GetAllTransactionsAsync(cancellationToken);
        return Ok(transactions);
    }

    [HttpGet("users")]
    [ProducesResponseType(typeof(IReadOnlyList<UserProfileDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UserProfileDto>>> GetAllUsers(CancellationToken cancellationToken)
    {
        var users = await _adminService.GetAllUsersAsync(cancellationToken);
        return Ok(users);
    }
}
