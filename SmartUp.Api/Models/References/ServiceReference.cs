using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Models.References;

public class ServiceReference
{
    public string? ServiceId { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? ShortName { get; set; }
    public string? MeasureCode { get; set; }
    public string? State { get; set; }
    public string? OrderNo { get; set; }

    public List<InventoryGroup>? Groups { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class ServiceReferencePostRequest
{
    public List<ServiceReference> Service { get; set; } = [];
}

public class ServiceReferenceGetFilter
{
    public string? Code { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class ServiceReferenceGetResponse
{
    public List<ServiceReference>? Service { get; set; }
    public Limits? Limits { get; set; }
}