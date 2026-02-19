using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Finance;

namespace SmartUp.Api.Services.Finance;

public class CashinService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "trade";

    public CashinService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        CashinPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/trade/txs/tcs/cashin$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<Cashin>> GetAsync(
        CashinGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<CashinGetResponse>(
            "b/trade/txs/tcs/cashin$export", filter, ProjectCode, cancellationToken);
        return new GetResult<Cashin>
        {
            Items = response?.Cashin ?? [],
            Limits = response?.Limits
        };
    }
}