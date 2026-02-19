using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Warehouse;

namespace SmartUp.Api.Services.Warehouse;

public class LogisticsService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "trade";

    public LogisticsService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        LogisticsPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/trade/txs/tdeal/logistics$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<Logistics>> GetAsync(
        LogisticsGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<LogisticsGetResponse>(
            "b/trade/txs/tdeal/logistics$export", filter, ProjectCode, cancellationToken);
        return new GetResult<Logistics>
        {
            Items = response?.Logistics ?? [],
            Limits = response?.Limits
        };
    }

    public async Task<PostResponse?> AttachCashRegisterAsync(
        AttachCashRegisterRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/trade/txs/tdeal/logistics$attach_cash_register", request, ProjectCode, cancellationToken);
}