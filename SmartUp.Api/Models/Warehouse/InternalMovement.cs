using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.Warehouse;

public class InternalMovement
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? MovementId { get; set; }
    public string? RequestId { get; set; }
    public string? MovementNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? FromMovementDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ToMovementDate { get; set; }
    public string? Status { get; set; }
    public string? FromWarehouseCode { get; set; }
    public string? ToWarehouseCode { get; set; }
    public string? ReasonCode { get; set; }
    public string? Note { get; set; }
    public string? Barcode { get; set; }

    public List<InternalMovementItem>? MovementItems { get; set; }
}

public class InternalMovementItem
{
    public string? ExternalId { get; set; }
    public string? MovementItemId { get; set; }
    public string? RequestItemId { get; set; }
    public string? ProductCode { get; set; }
    public string? InventoryKind { get; set; }
    public string? CardCode { get; set; }
    public string? SerialNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ExpiryDate { get; set; }
    public string? OnBalance { get; set; }
    public string? Quantity { get; set; }
    public string? BatchNumber { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class InternalMovementPostRequest
{
    public List<InternalMovement> Movement { get; set; } = [];
}

public class InternalMovementGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? MovementId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginFromMovementDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndFromMovementDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginToMovementDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndToMovementDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

public class InternalMovementStatusChangeRequest
{
    public List<MovementStatusChange> Movement { get; set; } = [];
}

// ── Response wrapper ─────────────────────────────────────────────

public class InternalMovementGetResponse
{
    public List<InternalMovement>? Movement { get; set; }
    public Limits? Limits { get; set; }
}