using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Equipment;

namespace SmartUp.Api.Services.Equipment;

public class EquipmentRequestService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public EquipmentRequestService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        EquipmentRequestPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mqpf/equipment_request$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<EquipmentRequest>> GetAsync(
        EquipmentRequestGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<EquipmentRequestGetResponse>(
            "b/anor/mxsx/mqpf/equipment_request$export", filter, ProjectCode, cancellationToken);
        return new GetResult<EquipmentRequest>
        {
            Items = response?.EquipmentRequest ?? [],
            Limits = response?.Limits
        };
    }

    public async Task<PostResponse?> ChangeStatusAsync(
        EquipmentRequestStatusChangeRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mqpf/equipment_request$change_status", request, ProjectCode, cancellationToken);
}