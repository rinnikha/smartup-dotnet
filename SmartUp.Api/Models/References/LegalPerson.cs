using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.References;

public class LegalPerson
{
    public string? PersonId { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? ShortName { get; set; }
    public string? RegionCode { get; set; }
    public string? IsBudgetarian { get; set; }
    public string? Tin { get; set; }
    public string? State { get; set; }
    public string? PrimaryPersonCode { get; set; }
    public string? ParentPersonCode { get; set; }
    public string? Barcode { get; set; }
    public string? VatCode { get; set; }
    public string? Cea { get; set; }
    public string? MainPhone { get; set; }
    public string? Email { get; set; }
    public string? Web { get; set; }
    public string? Address { get; set; }
    public string? PostAddress { get; set; }
    public string? AddressGuide { get; set; }
    public string? ZipCode { get; set; }
    public string? Latlng { get; set; }
    public string? IsClient { get; set; }
    public string? IsSupplier { get; set; }

    public List<InventoryGroup>? Groups { get; set; }
    public List<BankAccount>? BankAccounts { get; set; }
    public List<RoomCodeItem>? Rooms { get; set; }
}

public class BankAccount
{
    public string? BankAccountId { get; set; }
    public string? BankAccountCode { get; set; }
    public string? BankAccountName { get; set; }
    public string? IsMain { get; set; }
    public string? CurrencyCode { get; set; }
    public string? State { get; set; }
    public string? Note { get; set; }
    public string? Mfo { get; set; }
}

public class RoomCodeItem
{
    public string? RoomCode { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class LegalPersonPostRequest
{
    public List<LegalPerson> LegalPerson { get; set; } = [];
}

public class LegalPersonGetFilter
{
    public List<RoomCodeItem>? Rooms { get; set; }
    public string? Code { get; set; }
    public string? State { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class LegalPersonGetResponse
{
    public List<LegalPerson>? LegalPerson { get; set; }
    public Limits? Limits { get; set; }
}