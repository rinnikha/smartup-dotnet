using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.Documents;

public class SaleReturn
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? DealId { get; set; }
    public string? SubfilialCode { get; set; }
    public string? OrderDealId { get; set; }
    public string? DeliveryNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? DeliveryDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BookedDate { get; set; }
    [JsonConverter(typeof(SmartUpDateTimeConverter))]
    public DateTime? DealTime { get; set; }
    public string? Status { get; set; }
    public string? SalesManagerCode { get; set; }
    public string? SalesManagerId { get; set; }
    public string? SalesManagerName { get; set; }
    public string? ExpeditorCode { get; set; }
    public string? ExpeditorId { get; set; }
    public string? ExpeditorName { get; set; }
    public string? PersonCode { get; set; }
    public string? PersonId { get; set; }
    public string? PersonName { get; set; }
    public string? PersonLocalCode { get; set; }
    public string? CurrencyCode { get; set; }
    public string? OwnerPersonCode { get; set; }
    public string? ManagerCode { get; set; }
    public string? VanCode { get; set; }
    public string? ContractCode { get; set; }
    public string? ContractNumber { get; set; }
    public string? Note { get; set; }
    public string? ReturnReasonCode { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? PaymentTypeCode { get; set; }
    public string? TotalAmount { get; set; }

    public List<SaleReturnProduct>? ReturnProducts { get; set; }
}

public class SaleReturnProduct
{
    public string? ExternalId { get; set; }
    public string? ProductUnitId { get; set; }
    public string? ProductCode { get; set; }
    public string? ProductLocalCode { get; set; }
    public string? ProductName { get; set; }
    public string? SerialNumber { get; set; }
    public string? CardCode { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ExpiryDate { get; set; }
    public string? ReturnQuant { get; set; }
    public string? ProductPrice { get; set; }
    public string? OnBalance { get; set; }
    public string? InventoryKind { get; set; }
    public string? MarginKind { get; set; }
    public string? MarginValue { get; set; }
    public string? VatPercent { get; set; }
    public string? PriceTypeCode { get; set; }
    public string? WarehouseCode { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class SaleReturnPostRequest
{
    public List<SaleReturn> Return { get; set; } = [];
}

public class SaleReturnGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? DealId { get; set; }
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

public class SaleReturnGetResponse
{
    public List<SaleReturn>? Return { get; set; }
    public Limits? Limits { get; set; }
}