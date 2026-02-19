using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Warehouse;

namespace SmartUp.Api.Services.Warehouse;

public class WriteOffService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public WriteOffService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        WriteOffPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mkw/writeoff$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<WriteOff>> GetAsync(
        WriteOffGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<WriteOffGetResponse>(
            "b/anor/mxsx/mkw/writeoff$export", filter, ProjectCode, cancellationToken);
        return new GetResult<WriteOff>
        {
            Items = response?.Writeoff ?? [],
            Limits = response?.Limits
        };
    }
}