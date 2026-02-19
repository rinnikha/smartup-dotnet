using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.References;

public class InventoryPrice
{
    public string? InventoryCode { get; set; }
    public List<InventoryPriceTypeEntry>? PriceType { get; set; }
}

public class InventoryPriceTypeEntry
{
    public string? PriceTypeCode { get; set; }
    public string? CardCode { get; set; }
    public string? Price { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class InventoryPricePostRequest
{
    public List<InventoryPrice> Inventory { get; set; } = [];
}

public class InventoryPriceGetFilter
{
    public List<string>? PriceTypeCodes { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class InventoryPriceGetResponse
{
    public List<InventoryPrice>? Inventory { get; set; }
    public Limits? Limits { get; set; }
}