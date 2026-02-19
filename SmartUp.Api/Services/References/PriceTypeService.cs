using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Services.References;

public class PriceTypeService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public PriceTypeService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        PriceTypePostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/api/v2/mkr/price_type$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<PriceType>> GetAsync(
        PriceTypeGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<PriceTypeGetResponse>(
            "b/anor/api/v2/mkr/price_type$export", filter, ProjectCode, cancellationToken);
        return new GetResult<PriceType>
        {
            Items = response?.PriceType ?? [],
            Limits = response?.Limits
        };
    }
}