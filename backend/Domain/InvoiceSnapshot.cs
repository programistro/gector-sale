using GectorSale.Api.Data;

namespace GectorSale.Api.Domain;

public sealed class InvoiceSnapshot
{
    public string OrderNumber { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public PayerSnapshot Payer { get; set; } = new();
    public List<InvoiceSnapshotItem> Items { get; set; } = [];
}

public sealed class PayerSnapshot
{
    public string Name { get; set; } = string.Empty;
    public string Inn { get; set; } = string.Empty;
    public string Kpp { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}

public sealed class InvoiceSnapshotItem
{
    public int LineNo { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string SupplierSku { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public long UnitPriceKopecks { get; set; }
    public long LineTotalKopecks { get; set; }
    public string ShippingEta { get; set; } = string.Empty;
}

public static class InvoiceSnapshotFactory
{
    public static InvoiceSnapshot Create(OrderEntity order, IEnumerable<OrderItemEntity> items)
    {
        return new InvoiceSnapshot
        {
            OrderNumber = order.OrderNumber,
            InvoiceNumber = InvoiceNumberFor(order),
            Payer = new PayerSnapshot
            {
                Name = order.PayerName,
                Inn = order.PayerInn,
                Kpp = order.PayerKpp,
                Address = order.PayerAddress,
                Email = order.PayerEmail,
                Note = order.PayerNote,
            },
            Items = items
                .OrderBy(item => item.LineNo)
                .Select(item => new InvoiceSnapshotItem
                {
                    LineNo = item.LineNo,
                    ClientName = item.ClientName,
                    SupplierName = item.SupplierName ?? item.ClientName,
                    SupplierSku = item.SupplierSku ?? string.Empty,
                    Quantity = item.Quantity,
                    Unit = item.Unit,
                    UnitPriceKopecks = item.UnitPriceKopecks ?? 0,
                    LineTotalKopecks = item.LineTotalKopecks ?? 0,
                    ShippingEta = item.ShippingEta ?? string.Empty,
                })
                .ToList(),
        };
    }

    public static string InvoiceNumberFor(OrderEntity order) =>
        $"{(order.IsDemo ? "DEMO" : "INV")}-{order.OrderNumber}";
}
