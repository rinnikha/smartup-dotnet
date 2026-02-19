using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Models.Warehouse;

public class Stocktaking
{
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? StocktakingId { get; set; }
    public string? StocktakingNumber { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? StocktakingDate { get; set; }
    public string? Status { get; set; }
    public string? WarehouseCode { get; set; }
    public string? CurrencyCode { get; set; }
    public string? ReasonCode { get; set; }
    public string? Note { get; set; }

    public List<StocktakingItem>? StocktakingItems { get; set; }
}

public class StocktakingItem
{
    public string? ExternalId { get; set; }
    public string? StocktakingItemId { get; set; }
    public string? ProductCode { get; set; }
    public string? SerialNumber { get; set; }
    public string? InventoryKind { get; set; }
    public string? CardCode { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ExpiryDate { get; set; }
    public string? BatchNumber { get; set; }
    public string? Quantity { get; set; }
    public string? IncomePrice { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class StocktakingPostRequest
{
    public List<Stocktaking> Stocktaking { get; set; } = [];
}

public class StocktakingGetFilter
{
    public List<FilialCodeItem>? FilialCodes { get; set; }
    public string? FilialCode { get; set; }
    public string? ExternalId { get; set; }
    public string? StocktakingId { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginStocktakingDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndStocktakingDate { get; set; }
    public string? BeginCreatedOn { get; set; }
    public string? EndCreatedOn { get; set; }
    public string? BeginModifiedOn { get; set; }
    public string? EndModifiedOn { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class StocktakingGetResponse
{
    public List<Stocktaking>? Stocktaking { get; set; }
    public Limits? Limits { get; set; }
}