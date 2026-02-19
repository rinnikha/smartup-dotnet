using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Finance;

namespace SmartUp.Api.Services.Finance;

public class CashOperationsService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public CashOperationsService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        CashOperationPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mkcs/cash_operation$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<CashOperation>> GetAsync(
        CashOperationGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<CashOperationGetResponse>(
            "b/anor/mxsx/mkcs/cash_operation$export", filter, ProjectCode, cancellationToken);
        return new GetResult<CashOperation>
        {
            Items = response?.CashOperation ?? [],
            Limits = response?.Limits
        };
    }
}