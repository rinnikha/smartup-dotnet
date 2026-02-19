using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Finance;

namespace SmartUp.Api.Services.Finance;

public class BankOperationsService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public BankOperationsService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        BankOperationPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mkcs/bank_operation$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<BankOperation>> GetAsync(
        BankOperationGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<BankOperationGetResponse>(
            "b/anor/mxsx/mkcs/bank_operation$export", filter, ProjectCode, cancellationToken);
        return new GetResult<BankOperation>
        {
            Items = response?.BankOperation ?? [],
            Limits = response?.Limits
        };
    }
}