using System.Security.Claims;
using System.Text.Json;
using KampusPay.Application.Interfaces;
using KampusPay.Shared.Constants;
using KampusPay.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace KampusPay.Api.Middleware;

/// <summary>
/// Intercepts mutating transfer requests (POST /api/wallet/transfer), enforces
/// the presence of an Idempotency-Key header, serializes concurrent identical keys,
/// and replays previously committed responses without re-executing the transfer.
/// </summary>
public sealed class IdempotencyMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly IIdempotencyKeyLockProvider _lockProvider;
    private readonly ILogger<IdempotencyMiddleware> _logger;

    public IdempotencyMiddleware(
        RequestDelegate next,
        IIdempotencyKeyLockProvider lockProvider,
        ILogger<IdempotencyMiddleware> logger)
    {
        _next = next;
        _lockProvider = lockProvider;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IApplicationDbContext db)
    {
        if (!IsIdempotentTransferRequest(context.Request))
        {
            await _next(context);
            return;
        }

        // Let [Authorize] handle unauthenticated calls so they receive 401 Unauthorized.
        if (context.User.Identity?.IsAuthenticated != true)
        {
            await _next(context);
            return;
        }

        var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? context.User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdClaim, out var currentUserId))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderNames.IdempotencyKey, out var rawHeader) ||
            string.IsNullOrWhiteSpace(rawHeader.ToString()))
        {
            await WriteErrorAsync(
                context,
                StatusCodes.Status400BadRequest,
                "MISSING_IDEMPOTENCY_KEY",
                "Header Idempotency-Key wajib dikirim untuk mencegah pembayaran ganda.");
            return;
        }

        var idempotencyKey = rawHeader.ToString().Trim();
        if (idempotencyKey.Length > 100)
        {
            await WriteErrorAsync(
                context,
                StatusCodes.Status400BadRequest,
                "INVALID_IDEMPOTENCY_KEY",
                "Panjang Idempotency-Key maksimal 100 karakter.");
            return;
        }

        using var keyLock = await _lockProvider.AcquireLockAsync(idempotencyKey, context.RequestAborted);

        var existingLog = await db.IdempotencyLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.IdempotencyKey == idempotencyKey, context.RequestAborted);

        if (existingLog is not null)
        {
            if (existingLog.UserId != currentUserId)
            {
                await WriteErrorAsync(
                    context,
                    StatusCodes.Status409Conflict,
                    "IDEMPOTENCY_KEY_CONFLICT",
                    "Idempotency-Key sudah digunakan oleh akun lain.");
                return;
            }

            _logger.LogInformation(
                "Idempotency hit for key {IdempotencyKey} by user {UserId}. Returning cached response.",
                idempotencyKey,
                currentUserId);

            context.Response.StatusCode = existingLog.StatusCode;
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Headers[HeaderNames.IdempotencyReplayed] = "true";
            await context.Response.WriteAsync(existingLog.ResponseBody, context.RequestAborted);
            return;
        }

        context.Response.Headers[HeaderNames.IdempotencyReplayed] = "false";
        await _next(context);
    }

    private static bool IsIdempotentTransferRequest(HttpRequest request)
    {
        return HttpMethods.IsPost(request.Method) &&
               request.Path.Equals("/api/wallet/transfer", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task WriteErrorAsync(HttpContext context, int statusCode, string error, string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        var payload = new ApiErrorResponse
        {
            Error = error,
            Message = message,
            StatusCode = statusCode
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, JsonOptions));
    }
}
