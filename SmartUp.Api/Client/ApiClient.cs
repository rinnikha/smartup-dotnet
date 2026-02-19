using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using SmartUp.Api.Converters;
using SmartUp.Api.Exceptions;

namespace SmartUp.Api.Client;

public class ApiClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly SmartUpConfig _config;
    private readonly ILogger<ApiClient>? _logger;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly string _basicAuthHeader;

    public ApiClient(SmartUpConfig config, ILogger<ApiClient>? logger = null)
    {
        _config = config;
        _logger = logger;

        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{config.Username}:{config.Password}"));
        _basicAuthHeader = $"Basic {credentials}";

        var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
        };

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(config.BaseUrl.TrimEnd('/') + "/"),
            Timeout = config.Timeout
        };

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            Converters =
            {
                new SmartUpDateConverter(),
                new SmartUpDateTimeConverter(),
                new OrderStatusConverter()
            }
        };

        if (_config.Debug)
        {
            _logger?.LogDebug("SmartUp ApiClient initialized. BaseUrl: {BaseUrl}, FilialId: {FilialId}",
                _config.BaseUrl, _config.FilialId);
        }
    }

    public async Task<T?> PostAsync<T>(
        string endpoint,
        object? data = null,
        string? projectCode = null,
        CancellationToken cancellationToken = default)
    {
        return await ExecuteWithRetryAsync(async () =>
        {
            using var request = CreateRequest(endpoint, data, projectCode);

            if (_config.Debug)
            {
                _logger?.LogDebug("POST {Url}", request.RequestUri);
                if (data != null)
                    _logger?.LogDebug("Body: {Body}", JsonSerializer.Serialize(data, _jsonOptions));
            }

            using var response = await _httpClient.SendAsync(request, cancellationToken);

            if (_config.Debug)
                _logger?.LogDebug("Response: {StatusCode}", response.StatusCode);

            await HandleResponseAsync(response);

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<T>(content, _jsonOptions);
        }, cancellationToken);
    }

    private HttpRequestMessage CreateRequest(string endpoint, object? body, string? projectCode)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, endpoint.TrimStart('/'));

        request.Headers.TryAddWithoutValidation("Authorization", _basicAuthHeader);
        request.Headers.TryAddWithoutValidation("Accept", "application/json");

        var pc = projectCode ?? _config.ProjectCode;
        if (!string.IsNullOrEmpty(pc))
            request.Headers.TryAddWithoutValidation("project_code", pc);

        if (!string.IsNullOrEmpty(_config.FilialId))
            request.Headers.TryAddWithoutValidation("filial_id", _config.FilialId);

        if (body != null)
        {
            var json = JsonSerializer.Serialize(body, _jsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        return request;
    }

    private async Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> action, CancellationToken cancellationToken)
    {
        for (int attempt = 0; attempt < _config.RetryCount; attempt++)
        {
            try
            {
                return await action();
            }
            catch (SmartUpRateLimitException ex) when (attempt < _config.RetryCount - 1)
            {
                var delay = ex.RetryAfter ?? _config.RetryDelay;
                _logger?.LogWarning("Rate limit hit. Retrying in {Delay}s (attempt {A}/{T}).",
                    delay.TotalSeconds, attempt + 1, _config.RetryCount);
                await Task.Delay(delay, cancellationToken);
            }
            catch (HttpRequestException ex) when (attempt < _config.RetryCount - 1)
            {
                var delay = TimeSpan.FromSeconds(_config.RetryDelay.TotalSeconds * Math.Pow(2, attempt));
                _logger?.LogWarning(ex, "Connection error. Retrying in {Delay}s (attempt {A}/{T}).",
                    delay.TotalSeconds, attempt + 1, _config.RetryCount);
                await Task.Delay(delay, cancellationToken);
            }
        }

        throw new SmartUpException("Maximum retry attempts exceeded.");
    }

    private static async Task HandleResponseAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        var content = await response.Content.ReadAsStringAsync();

        var message = TryExtractMessage(content) ?? content;

        throw response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => new SmartUpAuthException(message, content),
            HttpStatusCode.NotFound => new SmartUpNotFoundException(message, content),
            HttpStatusCode.TooManyRequests => new SmartUpRateLimitException(message, content,
                response.Headers.RetryAfter?.Delta),
            HttpStatusCode.BadRequest => new SmartUpValidationException(message, content),
            _ when (int)response.StatusCode is >= 400 and < 500
                => new SmartUpValidationException((int)response.StatusCode, message, content),
            _ => new SmartUpException((int)response.StatusCode, message, content)
        };
    }

    private static string? TryExtractMessage(string content)
    {
        try
        {
            using var doc = JsonDocument.Parse(content);
            if (doc.RootElement.TryGetProperty("message", out var msg))
                return msg.GetString();
            if (doc.RootElement.TryGetProperty("error", out var err))
                return err.GetString();
        }
        catch { }
        return null;
    }

    public void Dispose() => _httpClient.Dispose();
}