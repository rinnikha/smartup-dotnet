using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Services.References;

public class InventoryPriceService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public InventoryPriceService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        InventoryPricePostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/api/v2/mkf/product_price$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<InventoryPrice>> GetAsync(
        InventoryPriceGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<InventoryPriceGetResponse>(
            "b/anor/api/v2/mkf/product_price$export", filter, ProjectCode, cancellationToken);
        return new GetResult<InventoryPrice>
        {
            Items = response?.Inventory ?? [],
            Limits = response?.Limits
        };
    }
}