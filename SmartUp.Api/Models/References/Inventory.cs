using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.References;

public class Inventory
{
    public string? InventoryId { get; set; }
    public string? ProductId { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? ShortName { get; set; }
    public string? WeightNetto { get; set; }
    public string? WeightBrutto { get; set; }
    public string? Litr { get; set; }
    public string? BoxTypeCode { get; set; }
    public string? BoxQuant { get; set; }
    public string? ProducerCode { get; set; }
    public string? MeasureCode { get; set; }
    public string? State { get; set; }
    public string? Barcodes { get; set; }
    public string? OrderNo { get; set; }
    public string? ArticleCode { get; set; }
    public string? Gtin { get; set; }
    public string? Ikpu { get; set; }
    public string? Tnved { get; set; }
    public string? MarkingGroupCode { get; set; }

    public List<InventoryGroup>? Groups { get; set; }
    public List<InventoryKindItem>? InventoryKinds { get; set; }
    public List<SectorCode>? SectorCodes { get; set; }
}

public class InventoryGroup
{
    public string? GroupCode { get; set; }
    public string? TypeCode { get; set; }
}

public class InventoryKindItem
{
    public string? InventoryKind { get; set; }
}

public class SectorCode
{
    public string? SectorCode2 { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class InventoryPostRequest
{
    public List<Inventory> Inventory { get; set; } = [];
}

public class InventoryGetFilter
{
    public string? Code { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class InventoryGetResponse
{
    public List<Inventory>? Inventory { get; set; }
    public Limits? Limits { get; set; }
}