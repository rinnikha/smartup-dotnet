using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.Warehouse;

public class Receipt
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? InputId { get; set; }
    public string? InputNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateTimeConverter))]
    public DateTime? InputTime { get; set; }
    public string? Status { get; set; }
    public string? WarehouseCode { get; set; }
    public string? Note { get; set; }

    public List<ReceiptItem>? InputItems { get; set; }
}

public class ReceiptItem
{
    public string? ExternalId { get; set; }
    public string? InputItemId { get; set; }
    public string? PurchaseId { get; set; }
    public string? PurchaseItemId { get; set; }
    public string? Quantity { get; set; }
    public string? ProductCode { get; set; }
    public string? SerialNumber { get; set; }
    public string? InventoryKind { get; set; }
    public string? CardCode { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ExpiryDate { get; set; }
    public string? BatchNumber { get; set; }
    public string? Price { get; set; }
    public string? VatPercent { get; set; }
    public string? VatAmount { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class ReceiptPostRequest
{
    public List<Receipt> Input { get; set; } = [];
}

public class ReceiptGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? InputId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginInputDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndInputDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class ReceiptGetResponse
{
    public List<Receipt>? Input { get; set; }
    public Limits? Limits { get; set; }
}