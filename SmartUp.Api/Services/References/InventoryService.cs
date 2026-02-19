using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Services.References;

public class InventoryService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public InventoryService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        InventoryPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mr/inventory$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<Inventory>> GetAsync(
        InventoryGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<InventoryGetResponse>(
            "b/anor/mxsx/mr/inventory$export", filter, ProjectCode, cancellationToken);
        return new GetResult<Inventory>
        {
            Items = response?.Inventory ?? [],
            Limits = response?.Limits
        };
    }
}