using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.Equipment;

public class EquipmentRequest
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? RequestId { get; set; }
    [JsonConverter(typeof(SmartUpDateTimeConverter))]
    public DateTime? RequestTime { get; set; }
    public string? RequestKind { get; set; }
    public string? PersonCode { get; set; }
    public string? RoomCode { get; set; }
    public string? RobotCode { get; set; }
    public string? WarehouseCode { get; set; }
    public string? ContractNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ContractBeginDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ContractEndDate { get; set; }
    public string? ContractCode { get; set; }
    public string? Status { get; set; }
    public string? Note { get; set; }

    public List<EquipmentRequestItem>? Items { get; set; }
}

public class EquipmentRequestItem
{
    public string? RequestItemId { get; set; }
    public string? EquipmentCode { get; set; }
    public string? EquipmentGroupCode { get; set; }
    public string? EquipmentTypeCode { get; set; }
    public string? SerialNumber { get; set; }
}

public class EquipmentRequestStatusChangeRequest
{
    public List<EquipmentRequestStatusChange> EquipmentRequest { get; set; } = [];
}

public class EquipmentRequestStatusChange
{
    public string? RequestId { get; set; }
    public string? Status { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class EquipmentRequestPostRequest
{
    public List<EquipmentRequest> EquipmentRequest { get; set; } = [];
}

public class EquipmentRequestGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? ExternalId { get; set; }
    public string? RequestId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginRequestDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndRequestDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class EquipmentRequestGetResponse
{
    public List<EquipmentRequest>? EquipmentRequest { get; set; }
    public Limits? Limits { get; set; }
}