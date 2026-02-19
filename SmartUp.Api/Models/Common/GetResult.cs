namespace SmartUp.Api.Models.Common;

public class GetResult<T>
{
    public List<T> Items { get; set; } = [];
    public Limits? Limits { get; set; }
}