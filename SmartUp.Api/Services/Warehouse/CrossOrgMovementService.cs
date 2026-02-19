using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Warehouse;

namespace SmartUp.Api.Services.Warehouse;

public class CrossOrgMovementService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public CrossOrgMovementService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        CrossOrgMovementPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mfm/movement$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<CrossOrgMovement>> GetAsync(
        CrossOrgMovementGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<CrossOrgMovementGetResponse>(
            "b/anor/mxsx/mfm/movement$export", filter, ProjectCode, cancellationToken);
        return new GetResult<CrossOrgMovement>
        {
            Items = response?.Movement ?? [],
            Limits = response?.Limits
        };
    }

    public async Task<PostResponse?> ChangeStatusAsync(
        CrossOrgMovementStatusChangeRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mfm/movement$change_status", request, ProjectCode, cancellationToken);
}