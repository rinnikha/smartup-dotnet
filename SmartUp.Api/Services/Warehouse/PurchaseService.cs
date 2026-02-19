using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Warehouse;

namespace SmartUp.Api.Services.Warehouse;

public class PurchaseService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public PurchaseService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        PurchasePostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mkw/purchase$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<Purchase>> GetAsync(
        PurchaseGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<PurchaseGetResponse>(
            "b/anor/mxsx/mkw/purchase$export", filter, ProjectCode, cancellationToken);
        return new GetResult<Purchase>
        {
            Items = response?.Purchase ?? [],
            Limits = response?.Limits
        };
    }
}