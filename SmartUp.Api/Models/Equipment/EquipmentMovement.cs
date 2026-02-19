using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.Equipment;

public class EquipmentMovement
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? MovementId { get; set; }
    public string? MovementNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateTimeConverter))]
    public DateTime? MovementTime { get; set; }
    public string? FromRoomCode { get; set; }
    public string? FromPersonCode { get; set; }
    public string? ToRoomCode { get; set; }
    public string? ToPersonCode { get; set; }
    public string? RobotCode { get; set; }
    public string? WarehouseCode { get; set; }
    public string? Status { get; set; }
    public string? Note { get; set; }

    public List<EquipmentMovementItem>? Items { get; set; }
}

public class EquipmentMovementItem
{
    public string? EquipmentCode { get; set; }
    public string? SerialNumber { get; set; }
}

public class EquipmentMovementStatusChangeRequest
{
    public List<EquipmentMovementStatusChange> EquipmentMovement { get; set; } = [];
}

public class EquipmentMovementStatusChange
{
    public string? MovementId { get; set; }
    public string? Status { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class EquipmentMovementPostRequest
{
    public List<EquipmentMovement> EquipmentMovement { get; set; } = [];
}

public class EquipmentMovementGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? MovementId { get; set; }
    public string? ExternalId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginMovementDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndMovementDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class EquipmentMovementGetResponse
{
    public List<EquipmentMovement>? EquipmentMovement { get; set; }
    public Limits? Limits { get; set; }
}