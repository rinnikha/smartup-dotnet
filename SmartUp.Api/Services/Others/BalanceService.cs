using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Others;

namespace SmartUp.Api.Services.Others;

public class BalanceService
{
    private readonly ApiClient _client;

    public BalanceService(ApiClient client) => _client = client;

    public async Task<GetResult<InventoryBalance>> GetInventoryBalanceAsync(
        InventoryBalanceGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<InventoryBalanceGetResponse>(
            "b/anor/mxsx/mkw/balance$export", filter, "anor", cancellationToken);
        return new GetResult<InventoryBalance>
        {
            Items = response?.Balance ?? [],
            Limits = response?.Limits
        };
    }

    public async Task<GetResult<EquipmentBalance>> GetEquipmentBalanceAsync(
        EquipmentBalanceGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<EquipmentBalanceGetResponse>(
            "b/trade/txs/tvt/equipment_balance$export_data", filter, "trade", cancellationToken);
        return new GetResult<EquipmentBalance>
        {
            Items = response?.EquipmentBalance ?? [],
            Limits = response?.Limits
        };
    }
}