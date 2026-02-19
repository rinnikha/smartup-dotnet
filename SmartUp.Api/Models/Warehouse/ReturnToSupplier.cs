using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.Warehouse;

public class ReturnToSupplier
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? ReturnId { get; set; }
    public string? ReturnNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateTimeConverter))]
    public DateTime? ReturnTime { get; set; }
    public string? Status { get; set; }
    public string? WarehouseCode { get; set; }
    public string? ReasonCode { get; set; }
    public string? CurrencyCode { get; set; }
    public string? SupplierCode { get; set; }
    public string? OwnerPersonCode { get; set; }
    public string? ContractCode { get; set; }
    public string? PurchaseId { get; set; }
    public string? InvoiceNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? InvoiceDate { get; set; }
    public string? Note { get; set; }

    public List<ReturnToSupplierItem>? ReturnItems { get; set; }
}

public class ReturnToSupplierItem
{
    public string? ExternalId { get; set; }
    public string? ReturnItemId { get; set; }
    public string? PurchaseItemId { get; set; }
    public string? InputId { get; set; }
    public string? InputItemId { get; set; }
    public string? SerialNumber { get; set; }
    public string? InventoryKind { get; set; }
    public string? OnBalance { get; set; }
    public string? ProductCode { get; set; }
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

public class ReturnToSupplierPostRequest
{
    public List<ReturnToSupplier> Return { get; set; } = [];
}

public class ReturnToSupplierGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? ReturnId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginReturnDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndReturnDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class ReturnToSupplierGetResponse
{
    public List<ReturnToSupplier>? Return { get; set; }
    public Limits? Limits { get; set; }
}