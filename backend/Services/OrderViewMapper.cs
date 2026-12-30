using GectorSale.Api.Contracts;
using GectorSale.Api.Data;
using GectorSale.Api.Domain;

namespace GectorSale.Api.Services;

public sealed class OrderViewMapper
{
    public OrderViewDto ToView(OrderEntity order)
    {
        var items = order.Items.OrderBy(item => item.LineNo).ToList();
        var matchedCount = items.Count(item => item.Status == ItemStatuses.Matched);
        var totalKopecks = items
            .Where(item => item.Status == ItemStatuses.Matched)
            .Sum(item => item.LineTotalKopecks ?? (item.UnitPriceKopecks ?? 0) * item.Quantity);

        var invoice = ActiveInvoice(order);

        return new OrderViewDto
        {
            PublicId = order.PublicId,
            OrderNumber = order.OrderNumber,
            ScenarioId = OrderStateMachine.ScenarioId(order),
            Step = order.Step,
            PaymentStatus = order.PaymentStatus,
            Confirmed = order.Confirmed,
            Action = OrderStateMachine.BuyerAction(order),
            Items = items.Select(item => new OrderItemDto
            {
                Id = item.LineNo,
                ClientName = item.ClientName,
                SupplierName = item.SupplierName,
                SupplierSku = item.SupplierSku,
                Quantity = item.Quantity,
                Unit = item.Unit,
                UnitPriceKopecks = item.UnitPriceKopecks,
                LineTotalKopecks = item.LineTotalKopecks,
                ShippingEta = item.ShippingEta,
                Status = item.Status,
            }).ToList(),
            Summary = new OrderSummaryDto
            {
                MatchedCount = matchedCount,
                PendingCount = items.Count - matchedCount,
                TotalCount = items.Count,
                TotalKopecks = totalKopecks,
                AllMatched = items.Count > 0 && matchedCount == items.Count,
                NoneMatched = matchedCount == 0,
            },
            Payer = new PayerDto
            {
                Name = order.PayerName,
                Inn = order.PayerInn,
                Kpp = order.PayerKpp,
                Address = order.PayerAddress,
                Email = order.PayerEmail,
                IsFictional = order.PayerIsFictional,
                Note = order.PayerNote,
            },
            Invoice = invoice is null ? null : ToInvoiceDto(order, invoice),
            UpdatedAt = order.UpdatedAt,
            Version = order.Version,
        };
    }

    public DemoScenarioSummaryDto ToSummary(OrderEntity order)
    {
        var items = order.Items.OrderBy(item => item.LineNo).ToList();
        var matchedCount = items.Count(item => item.Status == ItemStatuses.Matched);
        var totalKopecks = items
            .Where(item => item.Status == ItemStatuses.Matched)
            .Sum(item => item.LineTotalKopecks ?? (item.UnitPriceKopecks ?? 0) * item.Quantity);

        return new DemoScenarioSummaryDto
        {
            Key = order.PublicId,
            PublicId = order.PublicId,
            OrderNumber = order.OrderNumber,
            ScenarioId = OrderStateMachine.ScenarioId(order),
            Step = order.Step,
            PaymentStatus = order.PaymentStatus,
            Confirmed = order.Confirmed,
            Action = OrderStateMachine.BuyerAction(order),
            MatchedCount = matchedCount,
            PendingCount = items.Count - matchedCount,
            TotalCount = items.Count,
            TotalKopecks = totalKopecks,
            AllMatched = items.Count > 0 && matchedCount == items.Count,
            NoneMatched = matchedCount == 0,
        };
    }

    public static InvoiceEntity? ActiveInvoice(OrderEntity order) =>
        order.Invoices
            .Where(invoice => !invoice.Voided)
            .OrderByDescending(invoice => invoice.Version)
            .FirstOrDefault();

    public static string DownloadName(InvoiceEntity invoice)
    {
        var suffix = invoice.Scope == InvoiceScopes.Partial
            ? string.Empty
            : $"-{invoice.IncludedCount}-pozicii{(invoice.Paid ? "-oplachen" : string.Empty)}";
        return $"Gector-Sale-schet-{invoice.Number}{suffix}.pdf";
    }

    private static InvoiceDto ToInvoiceDto(OrderEntity order, InvoiceEntity invoice) =>
        new()
        {
            Number = invoice.Number,
            DownloadName = DownloadName(invoice),
            Url = $"/api/orders/{Uri.EscapeDataString(order.PublicId)}/invoice?v={invoice.Version}",
            Scope = invoice.Scope,
            Paid = invoice.Paid,
            IncludedCount = invoice.IncludedCount,
            TotalKopecks = invoice.TotalKopecks,
            Version = invoice.Version,
            IssuedAt = invoice.IssuedAt,
        };
}
