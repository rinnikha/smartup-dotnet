using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.Finance;

public class BankOperation
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? OperationId { get; set; }
    public string? SubfilialId { get; set; }
    public string? Posted { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? OperationDate { get; set; }
    public string? OperationNumber { get; set; }
    public string? BankTransNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BankTransDate { get; set; }
    public string? BankAccountCode { get; set; }
    public string? CashflowReasonCode { get; set; }
    public string? CashflowKind { get; set; }
    public string? CorrCoaCode { get; set; }
    public string? CorrPersonCode { get; set; }
    public string? CorrBankAccountCode { get; set; }
    public string? CurrencyCode { get; set; }
    public string? Amount { get; set; }
    public string? PaymentCode { get; set; }
    public string? Purpose { get; set; }
    public string? ResponsiblePersonCode { get; set; }
    public string? Note { get; set; }

    public List<FinanceRefCode>? RefCodes { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class BankOperationPostRequest
{
    public List<BankOperation> BankOperation { get; set; } = [];
}

public class BankOperationGetFilter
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

public class BankOperationGetResponse
{
    public List<BankOperation>? BankOperation { get; set; }
    public Limits? Limits { get; set; }
}