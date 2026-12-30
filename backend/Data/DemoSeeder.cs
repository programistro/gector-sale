using System.Text.Json;
using GectorSale.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace GectorSale.Api.Data;

/// <summary>
/// Создаёт шесть демо-заказов (по одному на экран) и умеет возвращать их к исходному состоянию.
/// Для сценариев 10 из 10 используется демонстрационная позиция № 10 из README.
/// </summary>
public static class DemoSeeder
{
    public const long ExpectedNineTotalKopecks = 13_178_600;
    public const long ExpectedTenTotalKopecks = 13_636_600;
    public const long MockTenthUnitPriceKopecks = 114_500;
    public const string MockTenthSupplierName = "Тройник ПВХ для наружной канализации DN160/110, 45°";
    public const string MockTenthSupplierSku = "DEMO-010";
    public const string MockTenthShippingEta = "3-5 рабочих дней после оплаты";

    private static readonly JsonSerializerOptions SnapshotJsonOptions = new(JsonSerializerDefaults.Web)
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>Сид при первом запуске: не перезаписывает уже изменённые пользователем демо-состояния.</summary>
    public static async Task EnsureSeededAsync(AppDbContext db, CancellationToken ct = default)
    {
        var existingKeys = await db.Orders
            .Where(order => order.IsDemo)
            .Select(order => order.PublicId)
            .ToListAsync(ct);

        var existingSet = existingKeys.ToHashSet(StringComparer.Ordinal);
        if (DemoScenarioKeys.All.All(existingSet.Contains))
        {
            return;
        }

        await ResetAsync(db, ct);
    }

    /// <summary>Сбрасывает только демо-заказы, удаляя их вместе с дочерними записями и идемпотентностью.</summary>
    public static async Task ResetAsync(AppDbContext db, CancellationToken ct = default)
    {
        var demoKeys = DemoScenarioKeys.All;
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        await db.IdempotencyRecords
            .Where(record => demoKeys.Contains(record.OrderPublicId))
            .ExecuteDeleteAsync(ct);

        await db.Orders
            .Where(order => order.IsDemo)
            .ExecuteDeleteAsync(ct);

        db.ChangeTracker.Clear();

        var seed = SeedData.Load();
        var now = DateTime.UtcNow;
        var demoOrders = BuildDemoOrders(seed, now);
        db.Orders.AddRange(demoOrders);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }

    public static List<OrderEntity> BuildDemoOrders(SeedOrderFile seed, DateTime now)
    {
        var baseItems = BuildItems(seed, allPending: false);
        var allPendingItems = BuildItems(seed, allPending: true);
        var fullItems = BuildItems(seed, allPending: false, completeTenth: true);

        var received = NewOrder(seed, OrderSteps.Received, PaymentStates.NotIssued, confirmed: false, now, 0);
        received.Items = CloneItems(allPendingItems, received);
        received.AuditEntries.Add(SeedAudit(received, OrderSteps.Received, now));

        var matching = NewOrder(seed, OrderSteps.Matching, PaymentStates.Unpaid, confirmed: false, now, 1);
        matching.Items = CloneItems(baseItems, matching);
        var partialSnapshotItems = matching.Items
            .Where(item => item.Status == ItemStatuses.Matched)
            .ToList();
        var partialInvoice = CreateInvoice(matching, partialSnapshotItems, InvoiceScopes.Partial,
            paid: false, version: 1, issuedAt: now.AddHours(-5), paidAt: null);
        matching.Invoices.Add(partialInvoice);
        matching.AuditEntries.Add(SeedAudit(matching, OrderSteps.Matching, now));

        var offer = NewOrder(seed, OrderSteps.Offer, PaymentStates.Unpaid, confirmed: false, now, 2);
        offer.Items = CloneItems(fullItems, offer);
        offer.Invoices.Add(CreateInvoice(offer, offer.Items.ToList(), InvoiceScopes.Full,
            paid: false, version: 1, issuedAt: now.AddHours(-3), paidAt: null));
        offer.AuditEntries.Add(SeedAudit(offer, OrderSteps.Offer, now));

        var confirmed = NewOrder(seed, OrderSteps.Offer, PaymentStates.Unpaid, confirmed: true, now, 3);
        confirmed.Items = CloneItems(fullItems, confirmed);
        confirmed.Invoices.Add(CreateInvoice(confirmed, confirmed.Items.ToList(), InvoiceScopes.Full,
            paid: false, version: 1, issuedAt: now.AddHours(-3), paidAt: null));
        confirmed.AuditEntries.Add(SeedAudit(confirmed, "confirmed", now));

        var shipment = NewOrder(seed, OrderSteps.Shipment, PaymentStates.Paid, confirmed: true, now, 4);
        shipment.Items = CloneItems(fullItems, shipment);
        var shipmentInvoice = CreateInvoice(shipment, shipment.Items.ToList(), InvoiceScopes.Full,
            paid: true, version: 1, issuedAt: now.AddHours(-4), paidAt: now.AddHours(-2));
        shipment.Invoices.Add(shipmentInvoice);
        shipment.Payments.Add(SeedPayment(shipment, shipmentInvoice, now.AddHours(-2)));
        shipment.AuditEntries.Add(SeedAudit(shipment, OrderSteps.Shipment, now));

        var shipped = NewOrder(seed, OrderSteps.Shipped, PaymentStates.Paid, confirmed: true, now, 5);
        shipped.Items = CloneItems(fullItems, shipped);
        var shippedInvoice = CreateInvoice(shipped, shipped.Items.ToList(), InvoiceScopes.Full,
            paid: true, version: 1, issuedAt: now.AddHours(-8), paidAt: now.AddHours(-6));
        shipped.Invoices.Add(shippedInvoice);
        shipped.Payments.Add(SeedPayment(shipped, shippedInvoice, now.AddHours(-6)));
        shipped.AuditEntries.Add(SeedAudit(shipped, OrderSteps.Shipped, now));

        return [received, matching, offer, confirmed, shipment, shipped];
    }

    private static OrderEntity NewOrder(
        SeedOrderFile seed, string step, string paymentStatus, bool confirmed, DateTime now, int index)
    {
        var publicId = index switch
        {
            0 => "received",
            1 => "matching",
            2 => "offer",
            3 => "confirmed",
            4 => "shipment",
            _ => "shipped",
        };

        return new OrderEntity
        {
            PublicId = publicId,
            AccessToken = $"demo-token-{publicId}",
            IsDemo = true,
            OrderNumber = seed.Number,
            Step = step,
            PaymentStatus = paymentStatus,
            Confirmed = confirmed,
            Version = 1,
            PayerName = seed.Payer.Name,
            PayerInn = seed.Payer.Inn,
            PayerKpp = seed.Payer.Kpp,
            PayerAddress = seed.Payer.Address,
            PayerEmail = seed.Payer.Email,
            PayerIsFictional = seed.Payer.IsFictional,
            PayerNote = seed.Payer.Note,
            CreatedAt = now.AddDays(-2).AddMinutes(-index * 17),
            UpdatedAt = now.AddMinutes(-(6 - index) * 19),
        };
    }

    private static List<OrderItemEntity> BuildItems(
        SeedOrderFile seed, bool allPending, bool completeTenth = false)
    {
        var items = new List<OrderItemEntity>();
        foreach (var seedItem in seed.Items.OrderBy(item => item.Id))
        {
            var isTenth = seedItem.Id == 10;
            if (allPending)
            {
                items.Add(new OrderItemEntity
                {
                    LineNo = seedItem.Id,
                    ClientName = seedItem.ClientName,
                    Quantity = seedItem.Quantity,
                    Unit = seedItem.Unit,
                    Status = ItemStatuses.Pending,
                });
                continue;
            }

            if (isTenth && !completeTenth)
            {
                items.Add(new OrderItemEntity
                {
                    LineNo = seedItem.Id,
                    ClientName = seedItem.ClientName,
                    Quantity = seedItem.Quantity,
                    Unit = seedItem.Unit,
                    Status = ItemStatuses.Pending,
                });
                continue;
            }

            if (isTenth && completeTenth)
            {
                var mockPrice = MockTenthUnitPriceKopecks;
                items.Add(new OrderItemEntity
                {
                    LineNo = seedItem.Id,
                    ClientName = seedItem.ClientName,
                    SupplierName = MockTenthSupplierName,
                    SupplierSku = MockTenthSupplierSku,
                    Quantity = seedItem.Quantity,
                    Unit = seedItem.Unit,
                    UnitPriceKopecks = mockPrice,
                    LineTotalKopecks = seedItem.Quantity * mockPrice,
                    ShippingEta = MockTenthShippingEta,
                    Status = ItemStatuses.Matched,
                });
                continue;
            }

            if (seedItem.Status != ItemStatuses.Matched ||
                seedItem.UnitPriceKopecks is null ||
                string.IsNullOrWhiteSpace(seedItem.SupplierName))
            {
                items.Add(new OrderItemEntity
                {
                    LineNo = seedItem.Id,
                    ClientName = seedItem.ClientName,
                    Quantity = seedItem.Quantity,
                    Unit = seedItem.Unit,
                    Status = ItemStatuses.Pending,
                });
                continue;
            }

            items.Add(new OrderItemEntity
            {
                LineNo = seedItem.Id,
                ClientName = seedItem.ClientName,
                SupplierName = seedItem.SupplierName,
                SupplierSku = seedItem.SupplierSku,
                Quantity = seedItem.Quantity,
                Unit = seedItem.Unit,
                UnitPriceKopecks = seedItem.UnitPriceKopecks,
                LineTotalKopecks = seedItem.Quantity * seedItem.UnitPriceKopecks,
                ShippingEta = seedItem.ShippingEta,
                Status = ItemStatuses.Matched,
            });
        }

        var total = items.Sum(item => item.LineTotalKopecks ?? 0);
        if (allPending && total != 0)
        {
            throw new InvalidOperationException("Pending demo order must not have a total.");
        }

        if (!allPending && !completeTenth && items.Count == 10 && total != ExpectedNineTotalKopecks)
        {
            throw new InvalidOperationException(
                $"Unexpected 9-item total: {total}, expected {ExpectedNineTotalKopecks}.");
        }

        return items;
    }

    private static List<OrderItemEntity> CloneItems(
        IEnumerable<OrderItemEntity> items, OrderEntity order)
    {
        return items.Select(item => new OrderItemEntity
        {
            OrderId = order.Id,
            LineNo = item.LineNo,
            ClientName = item.ClientName,
            SupplierName = item.SupplierName,
            SupplierSku = item.SupplierSku,
            Quantity = item.Quantity,
            Unit = item.Unit,
            UnitPriceKopecks = item.UnitPriceKopecks,
            LineTotalKopecks = item.LineTotalKopecks,
            ShippingEta = item.ShippingEta,
            Status = item.Status,
        }).ToList();
    }

    private static InvoiceEntity CreateInvoice(
        OrderEntity order,
        List<OrderItemEntity> snapshotItems,
        string scope,
        bool paid,
        int version,
        DateTime issuedAt,
        DateTime? paidAt)
    {
        var total = snapshotItems.Sum(item => item.LineTotalKopecks ?? 0);
        if (snapshotItems.Count == 10 && total != ExpectedTenTotalKopecks)
        {
            throw new InvalidOperationException(
                $"Unexpected 10-item total: {total}, expected {ExpectedTenTotalKopecks}.");
        }

        var snapshot = InvoiceSnapshotFactory.Create(order, snapshotItems);
        return new InvoiceEntity
        {
            OrderId = order.Id,
            Number = InvoiceSnapshotFactory.InvoiceNumberFor(order),
            Version = version,
            Scope = scope,
            IncludedCount = snapshotItems.Count,
            TotalKopecks = total,
            Paid = paid,
            Voided = false,
            IssuedAt = issuedAt,
            PaidAt = paidAt,
            SnapshotJson = JsonSerializer.Serialize(snapshot, SnapshotJsonOptions),
        };
    }

    private static PaymentEntity SeedPayment(OrderEntity order, InvoiceEntity invoice, DateTime createdAt)
    {
        return new PaymentEntity
        {
            OrderId = order.Id,
            Provider = "training",
            ExternalId = $"training-seed-{order.PublicId}",
            AmountKopecks = invoice.TotalKopecks,
            Status = "succeeded",
            CreatedAt = createdAt,
        };
    }

    private static AuditEntryEntity SeedAudit(OrderEntity order, string state, DateTime now)
    {
        return new AuditEntryEntity
        {
            OrderId = order.Id,
            Actor = "system",
            Action = "demo.seeded",
            DetailsJson = JsonSerializer.Serialize(new { state }),
            CreatedAt = now.AddMinutes(-30),
        };
    }
}
