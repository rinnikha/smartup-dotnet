using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Models.Others;

public class EquipmentBalance
{
    public string? FilialCode { get; set; }
    public string? PersonCode { get; set; }
    public string? PersonName { get; set; }
    public string? RoomCode { get; set; }
    public string? RoomName { get; set; }
    public string? EquipmentCode { get; set; }
    public string? EquipmentName { get; set; }
    public string? SerialNumber { get; set; }
    public string? Status { get; set; }
}

public class EquipmentBalanceGetFilter
{
    public string? Offset { get; set; }
    public string? Limit { get; set; }
    public string? FilialCode { get; set; }
    public List<RoomCodeItem>? RoomCodes { get; set; }
    public List<ProductTypeCode>? ProductTypeCodes { get; set; }
    public List<ProductCodeItem>? ProductCodes { get; set; }
}

public class ProductTypeCode
{
    public string? ProductTypeCode2 { get; set; }
}

public class ProductCodeItem
{
    public string? ProductCode { get; set; }
}

public class EquipmentBalanceGetResponse
{
    public List<EquipmentBalance>? EquipmentBalance { get; set; }
    public Limits? Limits { get; set; }
}