using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Services.References;

public class ProductGroupService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public ProductGroupService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        ProductGroupPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mr/product_group$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<ProductGroup>> GetAsync(
        ProductGroupGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<ProductGroupGetResponse>(
            "b/anor/mxsx/mr/product_group$export", filter, ProjectCode, cancellationToken);
        return new GetResult<ProductGroup>
        {
            Items = response?.ProductGroup ?? [],
            Limits = response?.Limits
        };
    }
}