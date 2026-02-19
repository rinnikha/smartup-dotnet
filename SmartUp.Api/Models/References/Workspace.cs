using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.References;

public class Workspace
{
    public string? RoomId { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? FilialCode { get; set; }
    public string? State { get; set; }
    public string? CreatedOn { get; set; }
    public string? ModifiedOn { get; set; }
}

// ── Filter ───────────────────────────────────────────────────────

public class WorkspaceGetFilter
{
    public string? Code { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class WorkspaceGetResponse
{
    public List<Workspace>? Room { get; set; }
    public Limits? Limits { get; set; }
}