namespace SmartUp.Api.Exceptions;

public class SmartUpException : Exception
{
    public int? StatusCode { get; }
    public string? RawResponse { get; }

    public SmartUpException(string message) : base(message) { }

    public SmartUpException(int statusCode, string message, string? rawResponse = null)
        : base(message)
    {
        StatusCode = statusCode;
        RawResponse = rawResponse;
    }

    public SmartUpException(string message, string? rawResponse)
        : base(message)
    {
        RawResponse = rawResponse;
    }
}

public class SmartUpAuthException : SmartUpException
{
    public SmartUpAuthException(string message, string? rawResponse = null)
        : base(401, message, rawResponse) { }
}

public class SmartUpNotFoundException : SmartUpException
{
    public SmartUpNotFoundException(string message, string? rawResponse = null)
        : base(404, message, rawResponse) { }
}

public class SmartUpRateLimitException : SmartUpException
{
    public TimeSpan? RetryAfter { get; }

    public SmartUpRateLimitException(string message, string? rawResponse = null, TimeSpan? retryAfter = null)
        : base(429, message, rawResponse)
    {
        RetryAfter = retryAfter;
    }
}

public class SmartUpValidationException : SmartUpException
{
    public SmartUpValidationException(string message, string? rawResponse = null)
        : base(400, message, rawResponse) { }

    public SmartUpValidationException(int statusCode, string message, string? rawResponse = null)
        : base(statusCode, message, rawResponse) { }
}