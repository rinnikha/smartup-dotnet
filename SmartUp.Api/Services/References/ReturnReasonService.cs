using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Services.References;

public class ReturnReasonService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public ReturnReasonService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        ReturnReasonPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mdeal/return_reason$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<ReturnReason>> GetAsync(
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<ReturnReasonGetResponse>(
            "b/anor/mxsx/mdeal/return_reason$export", new { }, ProjectCode, cancellationToken);
        return new GetResult<ReturnReason>
        {
            Items = response?.ReturnReason ?? [],
            Limits = response?.Limits
        };
    }
}