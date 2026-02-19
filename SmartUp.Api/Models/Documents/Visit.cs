using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.Documents;

public class Visit
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? VisitId { get; set; }
    public string? SubfilialCode { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? VisitDate { get; set; }
    [JsonConverter(typeof(SmartUpDateTimeConverter))]
    public DateTime? BeginTime { get; set; }
    [JsonConverter(typeof(SmartUpDateTimeConverter))]
    public DateTime? EndTime { get; set; }
    public string? Status { get; set; }
    public string? RoomCode { get; set; }
    public string? RoomName { get; set; }
    public string? RobotCode { get; set; }
    public string? SalesManagerCode { get; set; }
    public string? SalesManagerName { get; set; }
    public string? PersonCode { get; set; }
    public string? PersonName { get; set; }
    public string? PersonLocalCode { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public string? Note { get; set; }
    public string? CreatedOn { get; set; }
    public string? ModifiedOn { get; set; }
}

// ── Filter ───────────────────────────────────────────────────────

public class VisitGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? FilialCode { get; set; }
    public string? VisitId { get; set; }
    public string? ExternalId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginVisitDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndVisitDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class VisitGetResponse
{
    public List<Visit>? Visit { get; set; }
    public Limits? Limits { get; set; }
}