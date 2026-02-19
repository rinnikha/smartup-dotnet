using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Services.References;

public class ProducerService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public ProducerService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        ProducerPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mr/producer$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<Producer>> GetAsync(
        ProducerGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<ProducerGetResponse>(
            "b/anor/mxsx/mr/producer$export", filter, ProjectCode, cancellationToken);
        return new GetResult<Producer>
        {
            Items = response?.Producer ?? [],
            Limits = response?.Limits
        };
    }
}