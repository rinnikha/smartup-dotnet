using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.References;

public class PersonGroup
{
    public string? Code { get; set; }
    public string? PersonGroupId { get; set; }
    public string? Name { get; set; }
    public string? PersonKind { get; set; }
    public string? State { get; set; }

    public List<PersonGroupType>? PersonGroupTypes { get; set; }
}

public class PersonGroupType
{
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? State { get; set; }
    public string? OrderNo { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class PersonGroupPostRequest
{
    public List<PersonGroup> PersonGroup { get; set; } = [];
}

public class PersonGroupGetFilter
{
    public string? Code { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class PersonGroupGetResponse
{
    public List<PersonGroup>? PersonGroup { get; set; }
    public Limits? Limits { get; set; }
}