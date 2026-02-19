using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.Warehouse;

public class CrossOrgMovement
{
    public string? FromFilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? MovementId { get; set; }
    public string? SubfilialCode { get; set; }
    public string? ToSubfilialCode { get; set; }
    public string? FromRoomCode { get; set; }
    public string? FromRobotCode { get; set; }
    public string? FromRobotPersonCode { get; set; }
    public string? FromWarehouseCode { get; set; }
    [JsonConverter(typeof(SmartUpDateTimeConverter))]
    public DateTime? FromTime { get; set; }
    public string? ToFilialCode { get; set; }
    public string? ToWarehouseCode { get; set; }
    [JsonConverter(typeof(SmartUpDateTimeConverter))]
    public DateTime? ToTime { get; set; }
    public string? CurrencyCode { get; set; }
    public string? PriceTypeCode { get; set; }
    public string? PaymentTypeCode { get; set; }
    public string? CashRegisterId { get; set; }
    public string? RequestId { get; set; }
    public string? ReasonId { get; set; }
    public string? Note { get; set; }
    public string? Barcode { get; set; }
    public string? Amount { get; set; }
    public string? AmountBase { get; set; }
    public string? DeliveryNumber { get; set; }
    public string? ContractCode { get; set; }
    public string? Status { get; set; }

    public List<CrossOrgMovementItem>? MovementItems { get; set; }
}

public class CrossOrgMovementItem
{
    public string? ExternalId { get; set; }
    public string? MovementUnitId { get; set; }
    public string? RequestItemId { get; set; }
    public string? FromInventoryKind { get; set; }
    public string? OnBalance { get; set; }
    public string? ToInventoryKind { get; set; }
    public string? ProductCode { get; set; }
    public string? CardCode { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ExpiryDate { get; set; }
    public string? SerialNumber { get; set; }
    public string? Quantity { get; set; }
    public string? Price { get; set; }
    public string? Amount { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class CrossOrgMovementPostRequest
{
    public List<CrossOrgMovement> Movement { get; set; } = [];
}

public class CrossOrgMovementGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? MovementId { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

public class CrossOrgMovementStatusChangeRequest
{
    public List<MovementStatusChange> Movement { get; set; } = [];
}

public class MovementStatusChange
{
    public string? MovementId { get; set; }
    public string? Status { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class CrossOrgMovementGetResponse
{
    public List<CrossOrgMovement>? Movement { get; set; }
    public Limits? Limits { get; set; }
}