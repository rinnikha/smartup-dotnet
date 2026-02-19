using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.References;

public class Producer
{
    public string? PersonCode { get; set; }
    public string? State { get; set; }
    public string? Code { get; set; }
    public string? OrderNo { get; set; }
    public string? Name { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class ProducerPostRequest
{
    public List<Producer> Producer { get; set; } = [];
}

public class ProducerGetFilter
{
    public string? Code { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class ProducerGetResponse
{
    public List<Producer>? Producer { get; set; }
    public Limits? Limits { get; set; }
}