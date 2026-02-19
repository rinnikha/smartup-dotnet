namespace SmartUp.Api.Client;

public record SmartUpConfig
{
    public required string Username { get; init; }
    public required string Password { get; init; }

    public string BaseUrl { get; init; } = "https://smartup.online";

    public required string FilialId { get; init; }

    public string? ProjectCode { get; init; }

    public int RetryCount { get; init; } = 3;
    public TimeSpan RetryDelay { get; init; } = TimeSpan.FromSeconds(1);
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(60);
    public bool Debug { get; init; }
}