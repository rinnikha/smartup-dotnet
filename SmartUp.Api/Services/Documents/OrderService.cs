using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Services.Documents;

public class OrderService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "trade";

    public OrderService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        OrderPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/trade/txs/tdeal/order$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<Order>> GetAsync(
        OrderGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<OrderGetResponse>(
            "b/trade/txs/tdeal/order$export", filter, ProjectCode, cancellationToken);
        return new GetResult<Order>
        {
            Items = response?.Order ?? [],
            Limits = response?.Limits
        };
    }

    public async Task<PostResponse?> AttachDataAsync(
        OrderAttachDataRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/trade/txs/tdeal/order$attach_data", request, ProjectCode, cancellationToken);

    public async Task<PostResponse?> ChangeStatusAsync(
        OrderStatusChangeRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/trade/txs/tdeal/order$change_status", request, ProjectCode, cancellationToken);

    public async Task<PostResponse?> AttachMarkingCodesAsync(
        OrderMarkingCodesRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mdeal/order$import_order_marking_codes", request, "anor", cancellationToken);
}