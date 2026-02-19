using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.References;

public class PriceType
{
    public string? Name { get; set; }
    public string? Code { get; set; }
    public string? ShortName { get; set; }
    public string? WithCard { get; set; }
    public string? PriceTypeKind { get; set; }
    public string? CurrencyCode { get; set; }
    public string? State { get; set; }
}

// ── Requests / Filters ───────────────────────────────────────────

public class PriceTypePostRequest
{
    public List<PriceType> PriceType { get; set; } = [];
}

public class PriceTypeGetFilter
{
    public List<string>? ColumnList { get; set; }
    public string? Limit { get; set; }
    public string? Offset { get; set; }
}

// ── Response wrapper ─────────────────────────────────────────────

public class PriceTypeGetResponse
{
    public List<PriceType>? PriceType { get; set; }
    public Limits? Limits { get; set; }
}