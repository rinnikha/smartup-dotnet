namespace SmartUp.Api.Models.Common;

public class PostResponse
{
    public List<PostSuccess>? Successes { get; set; }
    public List<PostError>? Errors { get; set; }
    public Limits? Limits { get; set; }

    public bool HasErrors => Errors?.Count > 0;
    public bool IsFullySuccessful => !HasErrors;
}

public class PostSuccess
{
    public string? Code { get; set; }
}

public class PostError
{
    public string? Code { get; set; }
    public string? Message { get; set; }
}