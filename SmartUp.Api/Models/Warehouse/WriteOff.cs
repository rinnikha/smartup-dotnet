using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.Warehouse;

public class WriteOff
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? WriteoffId { get; set; }
    public string? WriteoffNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? WriteoffDate { get; set; }
    public string? Status { get; set; }
    public string? WarehouseCode { get; set; }
    public string? ReasonCode { get; set; }
    public string? CurrencyCode { get; set; }
    public string? Note { get; set; }

    public List<WriteOffItem>? WriteoffItems { get; set; }
}

public class WriteOffItem
{
    public string? ExternalId { get; set; }
    public string? WriteoffItemId { get; set; }
    public string? ProductCode { get; set; }
    public string? SerialNumber { get; set; }
    public string? InventoryKind { get; set; }
    public string? CardCode { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ExpiryDate { get; set; }
    public string? Quantity { get; set; }
    public string? BatchNumber { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class WriteOffPostRequest
{
    public List<WriteOff> Writeoff { get; set; } = [];
}

public class WriteOffGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? WriteoffId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginWriteoffDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndWriteoffDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class WriteOffGetResponse
{
    public List<WriteOff>? Writeoff { get; set; }
    public Limits? Limits { get; set; }
}