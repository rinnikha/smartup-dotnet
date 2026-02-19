using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.Finance;

public class Cashin
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? DealId { get; set; }
    public string? CashinId { get; set; }
    [JsonConverter(typeof(SmartUpDateTimeConverter))]
    public DateTime? CashinTime { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? CashinDate { get; set; }
    public string? CashinNumber { get; set; }
    public string? BillCollectorCode { get; set; }
    public string? ClientCode { get; set; }
    public string? SubfilialCode { get; set; }
    public string? ContractCode { get; set; }
    public string? PaymentTypeCode { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CashboxCode { get; set; }
    public string? BankAccountCode { get; set; }
    public string? Amount { get; set; }
    public string? Posted { get; set; }
    public string? Note { get; set; }
    public string? BankTransNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BankTransDate { get; set; }
    public string? Purpose { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class CashinPostRequest
{
    public List<Cashin> Cashin { get; set; } = [];
}

public class CashinGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? CashinId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginCashinDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndCashinDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class CashinGetResponse
{
    public List<Cashin>? Cashin { get; set; }
    public Limits? Limits { get; set; }
}