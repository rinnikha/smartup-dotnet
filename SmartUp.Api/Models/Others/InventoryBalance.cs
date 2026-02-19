using System.Text.Json.Serialization;
using SmartUp.Api.Converters;
using SmartUp.Api.Models.Common;

namespace SmartUp.Api.Models.Others;

public class InventoryBalance
{
    public string? FilialCode { get; set; }
    public string? WarehouseCode { get; set; }
    public string? WarehouseName { get; set; }
    public string? ProductCode { get; set; }
    public string? ProductName { get; set; }
    public string? InventoryKind { get; set; }
    public string? CardCode { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? ExpiryDate { get; set; }
    public string? BatchNumber { get; set; }
    public string? Quantity { get; set; }
    public string? Price { get; set; }
    public string? Amount { get; set; }
}

public class InventoryBalanceGetFilter
{
    public List<WarehouseCodeItem>? WarehouseCodes { get; set; }
    public string? FilialCode { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? BeginDate { get; set; }
    [JsonConverter(typeof(SmartUpDateConverter))]
    public DateTime? EndDate { get; set; }
}

public class WarehouseCodeItem
{
    public string? WarehouseCode { get; set; }
}

public class InventoryBalanceGetResponse
{
    public List<InventoryBalance>? Balance { get; set; }
    public Limits? Limits { get; set; }
}