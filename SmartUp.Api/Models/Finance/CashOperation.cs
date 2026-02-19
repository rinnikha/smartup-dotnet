using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.Finance;

public class CashOperation
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? OperationId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? OperationDate { get; set; }
    public string? OperationNumber { get; set; }
    public string? SubfilialCode { get; set; }
    public string? Posted { get; set; }
    public string? CashboxCode { get; set; }
    public string? CashflowReasonCode { get; set; }
    public string? CashflowKind { get; set; }
    public string? CorrCoaCode { get; set; }
    public string? CorrPersonCode { get; set; }
    public string? CurrencyCode { get; set; }
    public string? Amount { get; set; }
    public string? ResponsiblePersonCode { get; set; }
    public string? CollectorCode { get; set; }
    public string? Note { get; set; }

    public List<FinanceRefCode>? RefCodes { get; set; }
}

public class FinanceRefCode
{
    public string? RefType { get; set; }
    public string? RefId { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class CashOperationPostRequest
{
    public List<CashOperation> CashOperation { get; set; } = [];
}

public class CashOperationGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? OperationId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginOperationDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndOperationDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class CashOperationGetResponse
{
    public List<CashOperation>? CashOperation { get; set; }
    public Limits? Limits { get; set; }
}