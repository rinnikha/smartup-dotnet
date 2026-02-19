using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
// OrderStatusConverter is registered globally in ApiClient — no per-property attribute needed.

namespace SmartUp.Api.Models.Documents;

public enum OrderStatus
{
    Draft,         // "D"
    New,           // "B#N"
    InProgress,    // "B#E"
    WaitingToShip, // "B#W"
    Shipped,       // "B#S"
    Delivered,     // "B#V"
    Archived,      // "A"
    Cancelled      // "C"
}

public class Order
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? DealId { get; set; }
    public string? SubfilialCode { get; set; }
    public string? DeliveryNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? DeliveryDate { get; set; }
    public string? RoomCode { get; set; }
    public string? RobotCode { get; set; }
    [JsonConverter(typeof(SmartUpDateTimeConverter))]
    public DateTime? DealTime { get; set; }
    public OrderStatus? Status { get; set; }
    public string? SalesManagerCode { get; set; }
    public string? PersonCode { get; set; }
    public string? CurrencyCode { get; set; }
    public string? OwnerPersonCode { get; set; }
    public string? VanCode { get; set; }
    public string? ContractCode { get; set; }
    public string? ContractNumber { get; set; }
    public string? Note { get; set; }
    public string? DealNote { get; set; }
    public string? SelfShipment { get; set; }
    public string? DeliveryAddressShort { get; set; }
    public string? DeliveryAddressFull { get; set; }
    public string? MarkingAttachingMethod { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? InvoiceExternalId { get; set; }
    public string? ExpeditorCode { get; set; }
    public string? ExpeditorName { get; set; }
    public string? PaymentTypeCode { get; set; }
    public string? VisitPaymentTypeCode { get; set; }
    public string? DealMarginKind { get; set; }
    public string? DealMarginValue { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BookedDate { get; set; }
    public string? TotalAmount { get; set; }
    public string? RoomId { get; set; }
    public string? RoomName { get; set; }
    public string? LapCode { get; set; }
    public string? SalesManagerId { get; set; }
    public string? SalesManagerName { get; set; }
    public string? ExpeditorId { get; set; }
    public string? PersonId { get; set; }
    public string? PersonName { get; set; }
    public string? PersonLocalCode { get; set; }
    public string? PersonLatitude { get; set; }
    public string? PersonLongitude { get; set; }
    public string? PersonTin { get; set; }
    public string? ManagerCode { get; set; }
    public string? WithMarking { get; set; }
    public string? VisitId { get; set; }
    public string? TotalWeightNetto { get; set; }
    public string? TotalWeightBrutto { get; set; }
    public string? TotalLitre { get; set; }

    public List<OrderProduct>? OrderProducts { get; set; }
    public List<OrderGift>? OrderGifts { get; set; }
    public List<OrderAction>? OrderActions { get; set; }
    public List<OrderConsignment>? OrderConsignments { get; set; }
}

public class OrderProduct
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
    public string? OnBalance { get; set; }
    public string? InventoryKind { get; set; }
    public string? WarehouseCode { get; set; }
    public string? OrderQuant { get; set; }
    public string? SoldQuant { get; set; }
    public string? ReturnQuant { get; set; }
    public string? ProductPrice { get; set; }
    public string? PriceTypeCode { get; set; }
    public string? PriceTypeId { get; set; }
    public string? MarginKind { get; set; }
    public string? MarginValue { get; set; }
    public string? MarginAmount { get; set; }
    public string? VatPercent { get; set; }
    public string? VatAmount { get; set; }
    public string? SoldAmount { get; set; }
    public List<OrderProductDetail>? Details { get; set; }
    public List<OrderActionMargin>? ActionMargins { get; set; }
}

public class OrderProductDetail
{
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ExpiryDate { get; set; }
    public string? CardCode { get; set; }
    public string? BatchNumber { get; set; }
    public string? SoldQuant { get; set; }
}

public class OrderActionMargin
{
    public string? BonusCalcLevel { get; set; }
    public string? BonusId { get; set; }
    public string? MarginValue { get; set; }
    public string? MarginKind { get; set; }
    public string? ActionName { get; set; }
}

public class OrderGift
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
    public string? OnBalance { get; set; }
    public string? InventoryKind { get; set; }
    public string? WarehouseCode { get; set; }
    public string? OrderQuant { get; set; }
    public string? SoldQuant { get; set; }
    public string? ReturnQuant { get; set; }
}

public class OrderAction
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
    public string? OnBalance { get; set; }
    public string? InventoryKind { get; set; }
    public string? WarehouseCode { get; set; }
    public string? OrderQuant { get; set; }
    public string? SoldQuant { get; set; }
    public string? ReturnQuant { get; set; }
    public string? BonusId { get; set; }
}

public class OrderConsignment
{
    public string? ExternalId { get; set; }
    public string? ConsignmentUnitId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ConsignmentDate { get; set; }
    public string? ConsignmentAmount { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class OrderPostRequest
{
    public List<Order> Order { get; set; } = [];
}

public class OrderGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? DealId { get; set; }
    public List<OrderStatus>? Statuses { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginDealDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndDealDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? DeliveryDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
    public List<string>? ProducerCodes { get; set; }
}

public class OrderAttachDataRequest
{
    public List<OrderAttachData> Order { get; set; } = [];
}

public class OrderAttachData
{
    public string? DealId { get; set; }
    public string? DeliveryNumber { get; set; }
    public string? ExpeditorCode { get; set; }
    public string? VanCode { get; set; }
    public string? SelfShipment { get; set; }
    public string? Note { get; set; }
    public string? MarkingAttachingMethod { get; set; }
}

public class OrderStatusChangeRequest
{
    public List<OrderStatusChange> Order { get; set; } = [];
}

public class OrderStatusChange
{
    public string? DealId { get; set; }
    public OrderStatus? Status { get; set; }
}

public class OrderMarkingCodesRequest
{
    public string? DealId { get; set; }
    public List<OrderMarkingProduct>? Products { get; set; }
}

public class OrderMarkingProduct
{
    public string? ProductUnitId { get; set; }
    public List<string>? MarkingCodes { get; set; }
}

// ── Response wrappers ────────────────────────────────────────────

public class OrderGetResponse
{
    public List<Order>? Order { get; set; }
    public Limits? Limits { get; set; }
}

public class FilialCodeItem
{
    public string? FilialCode { get; set; }
}