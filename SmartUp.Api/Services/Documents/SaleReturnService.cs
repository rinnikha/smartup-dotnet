using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Services.Documents;

public class SaleReturnService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public SaleReturnService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        SaleReturnPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mdeal/return$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<SaleReturn>> GetAsync(
        SaleReturnGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<SaleReturnGetResponse>(
            "b/anor/mxsx/mdeal/return$export", filter, ProjectCode, cancellationToken);
        return new GetResult<SaleReturn>
        {
            Items = response?.Return ?? [],
            Limits = response?.Limits
        };
    }
}