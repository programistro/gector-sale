namespace GectorSale.Api.Contracts;

public sealed class OrderViewDto
{
    public string PublicId { get; init; } = string.Empty;
    public string OrderNumber { get; init; } = string.Empty;
    public string ScenarioId { get; init; } = string.Empty;
    public string Step { get; init; } = string.Empty;
    public string PaymentStatus { get; init; } = string.Empty;
    public bool Confirmed { get; init; }
    public string Action { get; init; } = "none";
    public List<OrderItemDto> Items { get; init; } = [];
    public OrderSummaryDto Summary { get; init; } = new();
    public PayerDto Payer { get; init; } = new();
    public InvoiceDto? Invoice { get; init; }
    public DateTime UpdatedAt { get; init; }
    public int Version { get; init; }
}

public sealed class OrderItemDto
{
    public int Id { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public string? SupplierName { get; init; }
    public string? SupplierSku { get; init; }
    public int Quantity { get; init; }
    public string Unit { get; init; } = string.Empty;
    public long? UnitPriceKopecks { get; init; }
    public long? LineTotalKopecks { get; init; }
    public string? ShippingEta { get; init; }
    public string Status { get; init; } = string.Empty;
}

public sealed class OrderSummaryDto
{
    public int MatchedCount { get; init; }
    public int PendingCount { get; init; }
    public int TotalCount { get; init; }
    public long TotalKopecks { get; init; }
    public bool AllMatched { get; init; }
    public bool NoneMatched { get; init; }
}

public sealed class PayerDto
{
    public string Name { get; init; } = string.Empty;
    public string Inn { get; init; } = string.Empty;
    public string Kpp { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool IsFictional { get; init; }
    public string Note { get; init; } = string.Empty;
}

public sealed class InvoiceDto
{
    public string Number { get; init; } = string.Empty;
    public string DownloadName { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public string Scope { get; init; } = string.Empty;
    public bool Paid { get; init; }
    public int IncludedCount { get; init; }
    public long TotalKopecks { get; init; }
    public int Version { get; init; }
    public DateTime IssuedAt { get; init; }
}

public sealed class DemoScenarioSummaryDto
{
    public string Key { get; init; } = string.Empty;
    public string PublicId { get; init; } = string.Empty;
    public string OrderNumber { get; init; } = string.Empty;
    public string ScenarioId { get; init; } = string.Empty;
    public string Step { get; init; } = string.Empty;
    public string PaymentStatus { get; init; } = string.Empty;
    public bool Confirmed { get; init; }
    public string Action { get; init; } = "none";
    public int MatchedCount { get; init; }
    public int PendingCount { get; init; }
    public int TotalCount { get; init; }
    public long TotalKopecks { get; init; }
    public bool AllMatched { get; init; }
    public bool NoneMatched { get; init; }
}
