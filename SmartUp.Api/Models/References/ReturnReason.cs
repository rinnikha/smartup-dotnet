using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.References;

public class ReturnReason
{
    public string? ReturnReasonId { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? State { get; set; }
    public string? OrderNo { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class ReturnReasonPostRequest
{
    public List<ReturnReason> ReturnReason { get; set; } = [];
}

// ── Response wrapper ─────────────────────────────────────────────

public class ReturnReasonGetResponse
{
    public List<ReturnReason>? ReturnReason { get; set; }
    public Limits? Limits { get; set; }
}