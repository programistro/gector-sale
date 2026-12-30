using System.Text.Json;
using GectorSale.Api.Contracts;
using GectorSale.Api.Data;
using GectorSale.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace GectorSale.Api.Services;

public sealed class OrderWorkflowService(
    AppDbContext db,
    OrderViewMapper mapper,
    OrderAccessService access,
    IdempotencyService idempotency)
{
    private static readonly JsonSerializerOptions JsonOptions = IdempotencyService.JsonOptions;

    public async Task<OrderEntity> LoadOrderAsync(
        string publicId, CancellationToken ct, bool tracking = true)
    {
        var query = db.Orders
            .Include(order => order.Items)
            .Include(order => order.Invoices)
            .AsSplitQuery();

        if (!tracking)
        {
            query = query.AsNoTracking();
        }

        var order = await query.FirstOrDefaultAsync(item => item.PublicId == publicId, ct);
        return order ?? throw ApiException.NotFound(
            "Order not found", $"Order '{publicId}' does not exist.");
    }

    public void EnsureAccess(OrderEntity order, HttpRequest request)
    {
        if (!access.HasAccess(order, request))
        {
            throw ApiException.Forbidden(
                "Order access denied",
                "Provide a valid order access token via X-Order-Token header or token query parameter.");
        }
    }

    public async Task<OrderViewDto> GetOrderViewAsync(
        string publicId, HttpRequest request, CancellationToken ct)
    {
        var order = await LoadOrderAsync(publicId, ct, tracking: false);
        EnsureAccess(order, request);
        return mapper.ToView(order);
    }

    public async Task<OrderViewDto> ConfirmAsync(
        string publicId, string? idempotencyKey, HttpRequest request, CancellationToken ct)
    {
        const string action = "offer.confirm";

        var replay = await idempotency.TryReplayAsync(idempotencyKey, publicId, action, ct);
        if (replay is not null)
        {
            return replay;
        }

        var order = await LoadOrderAsync(publicId, ct);
        EnsureAccess(order, request);

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        if (order.Step == OrderSteps.Offer && order.Confirmed)
        {
            // Повторное подтверждение без ключа идемпотентно: возвращаем актуальное состояние.
            var view = await FinishAsync(order, idempotencyKey, action, ct);
            await tx.CommitAsync(ct);
            return view;
        }

        if (!OrderStateMachine.CanConfirm(order))
        {
            throw ApiException.Conflict(
                "Offer cannot be confirmed",
                $"Order is at step '{order.Step}'; confirmation is only available when the offer is ready and not yet confirmed.");
        }

        var now = DateTime.UtcNow;
        order.Confirmed = true;
        order.UpdatedAt = now;
        order.Version++;

        db.AuditEntries.Add(new AuditEntryEntity
        {
            OrderId = order.Id,
            Actor = "buyer",
            Action = "offer.confirmed",
            DetailsJson = JsonSerializer.Serialize(new { order.Version }, JsonOptions),
            CreatedAt = now,
        });

        var result = await FinishAsync(order, idempotencyKey, action, ct);
        await tx.CommitAsync(ct);
        return result;
    }

    public async Task<OrderViewDto> PayAsync(
        string publicId, string? idempotencyKey, HttpRequest request, CancellationToken ct)
    {
        const string action = "payment.training";

        var replay = await idempotency.TryReplayAsync(idempotencyKey, publicId, action, ct);
        if (replay is not null)
        {
            return replay;
        }

        var order = await LoadOrderAsync(publicId, ct);
        EnsureAccess(order, request);

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        if (order.PaymentStatus == PaymentStates.Paid)
        {
            var view = await FinishAsync(order, idempotencyKey, action, ct);
            await tx.CommitAsync(ct);
            return view;
        }

        if (order.Step != OrderSteps.Offer || !order.Confirmed)
        {
            throw ApiException.Conflict(
                "Payment is not available",
                "Confirm the offer first: payment is available only for a confirmed offer.");
        }

        var invoice = OrderViewMapper.ActiveInvoice(order)
                      ?? throw ApiException.Conflict(
                          "Invoice not issued",
                          "The offer has no active invoice to pay.");

        var now = DateTime.UtcNow;
        invoice.Paid = true;
        invoice.PaidAt = now;
        order.PaymentStatus = PaymentStates.Paid;
        order.Step = OrderSteps.Shipment;
        order.UpdatedAt = now;
        order.Version++;

        db.Payments.Add(new PaymentEntity
        {
            OrderId = order.Id,
            Provider = "training",
            ExternalId = $"training-{Guid.NewGuid():N}",
            AmountKopecks = invoice.TotalKopecks,
            Status = "succeeded",
            CreatedAt = now,
        });

        db.AuditEntries.Add(new AuditEntryEntity
        {
            OrderId = order.Id,
            Actor = "buyer",
            Action = "payment.training_succeeded",
            DetailsJson = JsonSerializer.Serialize(new
            {
                invoiceNumber = invoice.Number,
                amountKopecks = invoice.TotalKopecks,
                order.Version,
            }, JsonOptions),
            CreatedAt = now,
        });

        var result = await FinishAsync(order, idempotencyKey, action, ct);
        await tx.CommitAsync(ct);
        return result;
    }

    public async Task<OrderViewDto> StartMatchingAsync(
        string publicId, CancellationToken ct)
    {
        var order = await LoadOrderAsync(publicId, ct);
        if (order.Step != OrderSteps.Received)
        {
            throw ApiException.Conflict(
                "Cannot start matching",
                $"Order is at step '{order.Step}'; matching can only start for a received order.");
        }

        var now = DateTime.UtcNow;
        order.Step = OrderSteps.Matching;
        order.UpdatedAt = now;
        order.Version++;
        AddStaffAudit(order, "matching.started", new { order.Version }, now);

        await db.SaveChangesAsync(ct);
        return mapper.ToView(order);
    }

    public async Task<OrderViewDto> MatchItemAsync(
        string publicId, int lineNo, MatchItemRequest request, CancellationToken ct)
    {
        var order = await LoadOrderAsync(publicId, ct);
        if (order.Step != OrderSteps.Matching)
        {
            throw ApiException.Conflict(
                "Cannot match item",
                $"Items can only be matched while the order is in 'matching' (current step: '{order.Step}').");
        }

        var item = order.Items.FirstOrDefault(entry => entry.LineNo == lineNo)
                   ?? throw ApiException.NotFound(
                       "Item not found", $"Item line {lineNo} does not exist in this order.");

        var supplierName = request.SupplierName.Trim();
        var supplierSku = request.SupplierSku.Trim();
        var shippingEta = request.ShippingEta.Trim();
        if (supplierName.Length == 0 || supplierSku.Length == 0 || shippingEta.Length == 0)
        {
            throw ApiException.Conflict(
                "Invalid item data",
                "SupplierName, SupplierSku and ShippingEta must not be blank.");
        }

        long lineTotal;
        try
        {
            lineTotal = checked(item.Quantity * request.UnitPriceKopecks);
        }
        catch (OverflowException)
        {
            throw ApiException.Conflict("Invalid price", "Unit price is too large for this quantity.");
        }

        var now = DateTime.UtcNow;
        item.SupplierName = supplierName;
        item.SupplierSku = supplierSku;
        item.UnitPriceKopecks = request.UnitPriceKopecks;
        item.LineTotalKopecks = lineTotal;
        item.ShippingEta = shippingEta;
        item.Status = ItemStatuses.Matched;
        order.UpdatedAt = now;
        order.Version++;

        AddStaffAudit(order, "item.matched", new
        {
            lineNo,
            supplierName,
            supplierSku,
            unitPriceKopecks = request.UnitPriceKopecks,
            lineTotalKopecks = lineTotal,
            order.Version,
        }, now);

        await db.SaveChangesAsync(ct);
        return mapper.ToView(order);
    }

    public async Task<OrderViewDto> PublishOfferAsync(string publicId, CancellationToken ct)
    {
        var order = await LoadOrderAsync(publicId, ct);
        if (order.Step != OrderSteps.Matching)
        {
            throw ApiException.Conflict(
                "Cannot publish offer",
                $"An offer can only be published from the 'matching' step (current step: '{order.Step}').");
        }

        var pendingLines = order.Items
            .Where(item => item.Status != ItemStatuses.Matched ||
                           item.UnitPriceKopecks is null ||
                           item.LineTotalKopecks is null)
            .Select(item => item.LineNo)
            .OrderBy(line => line)
            .ToList();

        if (pendingLines.Count > 0 || order.Items.Count == 0)
        {
            throw ApiException.Conflict(
                "Offer is incomplete",
                $"All items must be matched before publishing. Pending item lines: {string.Join(", ", pendingLines)}.");
        }

        var now = DateTime.UtcNow;
        var totalKopecks = order.Items.Sum(item => item.LineTotalKopecks ?? 0);
        var nextVersion = order.Invoices.Count == 0
            ? 1
            : order.Invoices.Max(invoice => invoice.Version) + 1;

        foreach (var existing in order.Invoices.Where(invoice => !invoice.Voided))
        {
            existing.Voided = true;
        }

        var snapshot = InvoiceSnapshotFactory.Create(order, order.Items);
        var invoice = new InvoiceEntity
        {
            OrderId = order.Id,
            Number = InvoiceSnapshotFactory.InvoiceNumberFor(order),
            Version = nextVersion,
            Scope = InvoiceScopes.Full,
            IncludedCount = order.Items.Count,
            TotalKopecks = totalKopecks,
            Paid = false,
            Voided = false,
            IssuedAt = now,
            SnapshotJson = JsonSerializer.Serialize(snapshot, JsonOptions),
        };
        // Новый счёт добавляем явно как Added: у сущности заранее задан Guid-ключ,
        // и одного добавления в навигацию недостаточно (EF может принять её за Modified).
        db.Invoices.Add(invoice);
        if (!order.Invoices.Contains(invoice))
        {
            order.Invoices.Add(invoice);
        }

        order.Step = OrderSteps.Offer;
        order.Confirmed = false;
        order.PaymentStatus = PaymentStates.Unpaid;
        order.UpdatedAt = now;
        order.Version++;

        AddStaffAudit(order, "offer.published", new
        {
            invoiceNumber = invoice.Number,
            invoiceVersion = invoice.Version,
            includedCount = invoice.IncludedCount,
            totalKopecks,
            order.Version,
        }, now);

        await db.SaveChangesAsync(ct);
        return mapper.ToView(order);
    }

    public async Task<OrderViewDto> HandToShipmentAsync(string publicId, CancellationToken ct)
    {
        var order = await LoadOrderAsync(publicId, ct);

        // Учебная оплата покупателя сразу переводит оплаченную заявку в shipment,
        // поэтому повторная передача уже переданной оплаченной заявки идемпотентна.
        if (order.Step == OrderSteps.Shipment && order.PaymentStatus == PaymentStates.Paid)
        {
            return mapper.ToView(order);
        }

        if (order.Step != OrderSteps.Offer || !order.Confirmed ||
            order.PaymentStatus != PaymentStates.Paid)
        {
            throw ApiException.Conflict(
                "Cannot hand to shipment",
                "The order must be confirmed and paid before it can be handed to shipment.");
        }

        var now = DateTime.UtcNow;
        order.Step = OrderSteps.Shipment;
        order.UpdatedAt = now;
        order.Version++;
        AddStaffAudit(order, "shipment.handed", new { order.Version }, now);
        await db.SaveChangesAsync(ct);
        return mapper.ToView(order);
    }

    public async Task<OrderViewDto> ShipAsync(string publicId, CancellationToken ct)
    {
        var order = await LoadOrderAsync(publicId, ct);
        if (order.Step != OrderSteps.Shipment)
        {
            throw ApiException.Conflict(
                "Cannot ship order",
                $"An order can only be shipped from the 'shipment' step (current step: '{order.Step}').");
        }

        var now = DateTime.UtcNow;
        order.Step = OrderSteps.Shipped;
        order.UpdatedAt = now;
        order.Version++;
        AddStaffAudit(order, "order.shipped", new { order.Version }, now);
        await db.SaveChangesAsync(ct);
        return mapper.ToView(order);
    }

    public async Task<List<DemoScenarioSummaryDto>> GetDemoSummariesAsync(CancellationToken ct)
    {
        var orders = await db.Orders
            .Where(order => order.IsDemo)
            .Include(order => order.Items)
            .Include(order => order.Invoices)
            .AsSplitQuery()
            .AsNoTracking()
            .ToListAsync(ct);

        var byKey = orders
            .GroupBy(order => order.PublicId)
            .ToDictionary(group => group.Key, group => group.First());

        return DemoScenarioKeys.All
            .Where(byKey.ContainsKey)
            .Select(key => mapper.ToSummary(byKey[key]))
            .ToList();
    }

    private async Task<OrderViewDto> FinishAsync(
        OrderEntity order, string? idempotencyKey, string action, CancellationToken ct)
    {
        var view = mapper.ToView(order);
        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            idempotency.AddRecord(idempotencyKey, order.PublicId, action, view);
        }

        await db.SaveChangesAsync(ct);
        return view;
    }

    private void AddStaffAudit(OrderEntity order, string action, object details, DateTime now)
    {
        db.AuditEntries.Add(new AuditEntryEntity
        {
            OrderId = order.Id,
            Actor = "staff",
            Action = action,
            DetailsJson = JsonSerializer.Serialize(details, JsonOptions),
            CreatedAt = now,
        });
    }
}
