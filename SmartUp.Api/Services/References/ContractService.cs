using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Services.References;

public class ContractService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public ContractService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        ContractPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mkf/contract$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<Contract>> GetAsync(
        ContractGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<ContractGetResponse>(
            "b/anor/mxsx/mkf/contract$export", filter, ProjectCode, cancellationToken);
        return new GetResult<Contract>
        {
            Items = response?.Contract ?? [],
            Limits = response?.Limits
        };
    }
}