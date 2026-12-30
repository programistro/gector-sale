using System.Text.Json;

namespace GectorSale.Api.Data;

/// <summary>Загрузка учебной заявки из Seed/order.json (копия исходного order.json).</summary>
public static class SeedData
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static SeedOrderFile Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Seed", "order.json");
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Seed file not found: {path}");
        }

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<SeedOrderFile>(json, JsonOptions)
               ?? throw new InvalidOperationException("Seed order.json is empty or invalid.");
    }
}

public sealed class SeedOrderFile
{
    public string Number { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public long TotalKopecks { get; set; }
    public SeedPayer Payer { get; set; } = new();
    public List<SeedOrderItem> Items { get; set; } = [];
}

public sealed class SeedPayer
{
    public string Name { get; set; } = string.Empty;
    public string Inn { get; set; } = string.Empty;
    public string Kpp { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsFictional { get; set; }
    public string Note { get; set; } = string.Empty;
}

public sealed class SeedOrderItem
{
    public int Id { get; set; }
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
