using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Warehouse;

namespace SmartUp.Api.Services.Warehouse;

public class StocktakingService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public StocktakingService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        StocktakingPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mkw/stocktaking$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<Stocktaking>> GetAsync(
        StocktakingGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<StocktakingGetResponse>(
            "b/anor/mxsx/mkw/stocktaking$export", filter, ProjectCode, cancellationToken);
        return new GetResult<Stocktaking>
        {
            Items = response?.Stocktaking ?? [],
            Limits = response?.Limits
        };
    }
}