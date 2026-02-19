using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.Warehouse;

public class Purchase
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? PurchaseId { get; set; }
    public string? PurchaseNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateTimeConverter))]
    public DateTime? PurchaseTime { get; set; }
    public string? OrderId { get; set; }
    public string? StatusCode { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? InputDate { get; set; }
    public string? SupplierCode { get; set; }
    public string? ContractCode { get; set; }
    public string? WarehouseCode { get; set; }
    public string? CurrencyCode { get; set; }
    public string? InvoiceNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? InvoiceDate { get; set; }
    public string? TotalMarginKind { get; set; }
    public string? TotalMarginValue { get; set; }
    public string? Note { get; set; }
    public string? Posted { get; set; }

    public List<PurchaseItem>? PurchaseItems { get; set; }
}

public class PurchaseItem
{
    public string? ExternalId { get; set; }
    public string? PurchaseItemId { get; set; }
    public string? ProductCode { get; set; }
    public string? OrderItemId { get; set; }
    public string? OnBalance { get; set; }
    public string? SerialNumber { get; set; }
    public string? InventoryKind { get; set; }
    public string? CardCode { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ExpiryDate { get; set; }
    public string? Quantity { get; set; }
    public string? Price { get; set; }
    public string? MarginKind { get; set; }
    public string? MarginValue { get; set; }
    public string? VatPercent { get; set; }
    public string? VatAmount { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class PurchasePostRequest
{
    public List<Purchase> Purchase { get; set; } = [];
}

public class PurchaseGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? PurchaseId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginPurchaseDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndPurchaseDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class PurchaseGetResponse
{
    public List<Purchase>? Purchase { get; set; }
    public Limits? Limits { get; set; }
}