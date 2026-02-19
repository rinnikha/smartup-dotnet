using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.References;

public class Contract
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? ContractId { get; set; }
    public string? Code { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ContractDate { get; set; }
    public string? ContractNumber { get; set; }
    public string? Name { get; set; }
    public string? PersonCode { get; set; }
    public string? CurrencyCode { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ExpiryDate { get; set; }
    public string? Note { get; set; }
    public string? InitialAmount { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? InitialExpiryDate { get; set; }
    public string? State { get; set; }
    public string? IsMain { get; set; }

    public List<SubContract>? SubContracts { get; set; }
}

public class SubContract
{
    public string? SubContractId { get; set; }
    public string? ExternalId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? SubContractDate { get; set; }
    public string? SubContractNumber { get; set; }
    public string? Amount { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ExpiryDate { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class ContractPostRequest
{
    public List<Contract> Contract { get; set; } = [];
}

public class ContractGetFilter
{
    public FilialCodeItem? FilialCodes { get; set; }
    public string? Code { get; set; }
    public string? ContractId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginContractDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndContractDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class ContractGetResponse
{
    public List<Contract>? Contract { get; set; }
    public Limits? Limits { get; set; }
}