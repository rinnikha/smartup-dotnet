using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Equipment;

namespace SmartUp.Api.Services.Equipment;

public class EquipmentMovementService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public EquipmentMovementService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        EquipmentMovementPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mqpf/equipment_movement$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<EquipmentMovement>> GetAsync(
        EquipmentMovementGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<EquipmentMovementGetResponse>(
            "b/anor/mxsx/mqpf/equipment_movement$export", filter, ProjectCode, cancellationToken);
        return new GetResult<EquipmentMovement>
        {
            Items = response?.EquipmentMovement ?? [],
            Limits = response?.Limits
        };
    }

    public async Task<PostResponse?> ChangeStatusAsync(
        EquipmentMovementStatusChangeRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mqpf/equipment_movement$change_status", request, ProjectCode, cancellationToken);
}