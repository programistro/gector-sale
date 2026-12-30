using System.ComponentModel.DataAnnotations;

namespace GectorSale.Api.Contracts;

public sealed class MatchItemRequest
{
    [Required]
    [MaxLength(500)]
    public string SupplierName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string SupplierSku { get; set; } = string.Empty;

    [Range(1, long.MaxValue)]
    public long UnitPriceKopecks { get; set; }

    [Required]
    [MaxLength(200)]
    public string ShippingEta { get; set; } = string.Empty;
}
