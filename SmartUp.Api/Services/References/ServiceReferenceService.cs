using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Services.References;

public class ServiceReferenceService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public ServiceReferenceService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        ServiceReferencePostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mr/service$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<ServiceReference>> GetAsync(
        ServiceReferenceGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<ServiceReferenceGetResponse>(
            "b/anor/mxsx/mr/service$export", filter, ProjectCode, cancellationToken);
        return new GetResult<ServiceReference>
        {
            Items = response?.Service ?? [],
            Limits = response?.Limits
        };
    }
}