using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.References;

public class NaturalPerson
{
    public string? PersonId { get; set; }
    public string? Code { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? MiddleName { get; set; }
    public string? Birthday { get; set; }
    public string? Gender { get; set; }
    public string? RegionCode { get; set; }
    public string? Address { get; set; }
    public string? PostAddress { get; set; }
    public string? IsBudgetarian { get; set; }
    public string? State { get; set; }
    public string? LegalPersonCode { get; set; }
    public string? Web { get; set; }
    public string? Telegram { get; set; }
    public string? IsClient { get; set; }
    public string? IsSupplier { get; set; }
    public string? MainPhone { get; set; }
    public string? Email { get; set; }
    public string? Latlng { get; set; }

    public List<InventoryGroup>? Groups { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class NaturalPersonPostRequest
{
    public List<NaturalPerson> NaturalPerson { get; set; } = [];
}

public class NaturalPersonGetFilter
{
    public List<RoomCodeItem>? Rooms { get; set; }
    public string? Code { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class NaturalPersonGetResponse
{
    public List<NaturalPerson>? NaturalPerson { get; set; }
    public Limits? Limits { get; set; }
}