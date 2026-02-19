using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.Warehouse;

public class Logistics
{
    public string? LogisticsId { get; set; }
    public string? ExternalId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? DeliveryDate { get; set; }
    public string? ExpeditorCode { get; set; }
    public string? ExpeditorName { get; set; }
    public string? VanCode { get; set; }
    public string? VanName { get; set; }
    public string? Lap { get; set; }
    public string? BeginLocation { get; set; }
    public string? EndLocation { get; set; }
    public string? CashRegisterId { get; set; }
    public string? CashRegisterName { get; set; }

    public List<LogisticsDeal>? Deals { get; set; }
}

public class LogisticsDeal
{
    public string? DealId { get; set; }
    public string? Status { get; set; }
    public string? ExternalId { get; set; }
}

public class AttachCashRegisterRequest
{
    public string? VanId { get; set; }
    public string? CashRegisterId { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class LogisticsPostRequest
{
    public List<Logistics> Logistics { get; set; } = [];
}

public class LogisticsGetFilter
{
    public List<Logistics>? Logistics { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class LogisticsGetResponse
{
    public List<Logistics>? Logistics { get; set; }
    public Limits? Limits { get; set; }
}