using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.References;

public class ProductGroup
{
    public string? Code { get; set; }
    public string? ProductGroupId { get; set; }
    public string? Name { get; set; }
    public string? ProductKind { get; set; }
    public string? State { get; set; }

    public List<ProductGroupType>? ProductGroupTypes { get; set; }
}

public class ProductGroupType
{
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? State { get; set; }
    public string? OrderNo { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class ProductGroupPostRequest
{
    public List<ProductGroup> ProductGroup { get; set; } = [];
}

public class ProductGroupGetFilter
{
    public string? Code { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class ProductGroupGetResponse
{
    public List<ProductGroup>? ProductGroup { get; set; }
    public Limits? Limits { get; set; }
}