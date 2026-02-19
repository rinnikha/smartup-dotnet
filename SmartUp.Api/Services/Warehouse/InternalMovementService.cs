using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Warehouse;

namespace SmartUp.Api.Services.Warehouse;

public class InternalMovementService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public InternalMovementService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        InternalMovementPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mkw/movement$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<InternalMovement>> GetAsync(
        InternalMovementGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<InternalMovementGetResponse>(
            "b/anor/mxsx/mkw/movement$export", filter, ProjectCode, cancellationToken);
        return new GetResult<InternalMovement>
        {
            Items = response?.Movement ?? [],
            Limits = response?.Limits
        };
    }

    public async Task<PostResponse?> ChangeStatusAsync(
        InternalMovementStatusChangeRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mkw/movement$change_status", request, ProjectCode, cancellationToken);
}