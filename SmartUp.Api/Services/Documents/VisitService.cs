using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Services.Documents;

public class VisitService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "trade";

    public VisitService(ApiClient client) => _client = client;

    public async Task<GetResult<Visit>> GetAsync(
        VisitGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<VisitGetResponse>(
            "b/trade/txs/tvt/visit$export", filter, ProjectCode, cancellationToken);
        return new GetResult<Visit>
        {
            Items = response?.Visit ?? [],
            Limits = response?.Limits
        };
    }
}