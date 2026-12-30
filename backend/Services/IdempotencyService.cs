using System.Text.Json;
using GectorSale.Api.Contracts;
using GectorSale.Api.Data;
using GectorSale.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace GectorSale.Api.Services;

public sealed class IdempotencyService(AppDbContext db)
{
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public async Task<OrderViewDto?> TryReplayAsync(
        string? key, string publicId, string action, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return null;
        }

        var trimmed = key.Trim();
        var record = await db.IdempotencyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Key == trimmed, ct);

        if (record is null)
        {
            return null;
        }

        if (record.OrderPublicId != publicId || record.Action != action)
        {
            throw ApiException.Conflict(
                "Idempotency key conflict",
                "This Idempotency-Key was already used for a different order or action.");
        }

        return JsonSerializer.Deserialize<OrderViewDto>(record.ResponseJson, JsonOptions)
               ?? throw new InvalidOperationException("Stored idempotent response is invalid.");
    }

    public void AddRecord(string key, string publicId, string action, OrderViewDto response)
    {
        var trimmed = key.Trim();
        db.IdempotencyRecords.Add(new IdempotencyRecordEntity
        {
            Key = trimmed,
            OrderPublicId = publicId,
            Action = action,
            StatusCode = StatusCodes.Status200OK,
            ResponseJson = JsonSerializer.Serialize(response, JsonOptions),
            CreatedAt = DateTime.UtcNow,
        });
    }
}
