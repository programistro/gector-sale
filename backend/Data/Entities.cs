namespace GectorSale.Api.Data;

public class OrderEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string PublicId { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public bool IsDemo { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string Step { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public bool Confirmed { get; set; }
    public int Version { get; set; } = 1;

    public string PayerName { get; set; } = string.Empty;
    public string PayerInn { get; set; } = string.Empty;
    public string PayerKpp { get; set; } = string.Empty;
    public string PayerAddress { get; set; } = string.Empty;
    public string PayerEmail { get; set; } = string.Empty;
    public bool PayerIsFictional { get; set; }
    public string PayerNote { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public List<OrderItemEntity> Items { get; set; } = [];
    public List<InvoiceEntity> Invoices { get; set; } = [];
    public List<PaymentEntity> Payments { get; set; } = [];
    public List<AuditEntryEntity> AuditEntries { get; set; } = [];
}

public class OrderItemEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public OrderEntity? Order { get; set; }

    public int LineNo { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string? SupplierName { get; set; }
    public string? SupplierSku { get; set; }
    public int Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public long? UnitPriceKopecks { get; set; }
    public long? LineTotalKopecks { get; set; }
    public string? ShippingEta { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class InvoiceEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public OrderEntity? Order { get; set; }

    public string Number { get; set; } = string.Empty;
    public int Version { get; set; } = 1;
    public string Scope { get; set; } = string.Empty;
    public int IncludedCount { get; set; }
    public long TotalKopecks { get; set; }
    public bool Paid { get; set; }
    public bool Voided { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime? PaidAt { get; set; }

    /// <summary>Неизменяемый снимок позиций и реквизитов на момент выставления счёта.</summary>
    public string SnapshotJson { get; set; } = "{}";
}

public class PaymentEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public OrderEntity? Order { get; set; }

    public string Provider { get; set; } = string.Empty;
    public string ExternalId { get; set; } = string.Empty;
    public long AmountKopecks { get; set; }
    public string Status { get; set; } = "succeeded";
    public DateTime CreatedAt { get; set; }
}

public class AuditEntryEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public OrderEntity? Order { get; set; }

    public string Actor { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string DetailsJson { get; set; } = "{}";
    public DateTime CreatedAt { get; set; }
}

public class IdempotencyRecordEntity
{
    public string Key { get; set; } = string.Empty;
    public string OrderPublicId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string ResponseJson { get; set; } = "{}";
    public DateTime CreatedAt { get; set; }
}
