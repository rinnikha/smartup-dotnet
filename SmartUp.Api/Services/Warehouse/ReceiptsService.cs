using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Warehouse;

namespace SmartUp.Api.Services.Warehouse;

public class ReceiptsService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public ReceiptsService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        ReceiptPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mkw/input$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<Receipt>> GetAsync(
        ReceiptGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<ReceiptGetResponse>(
            "b/anor/mxsx/mkw/input$export", filter, ProjectCode, cancellationToken);
        return new GetResult<Receipt>
        {
            Items = response?.Input ?? [],
            Limits = response?.Limits
        };
    }
}