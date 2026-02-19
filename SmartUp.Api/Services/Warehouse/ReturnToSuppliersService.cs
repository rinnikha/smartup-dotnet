using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.Warehouse;

namespace SmartUp.Api.Services.Warehouse;

public class ReturnToSuppliersService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public ReturnToSuppliersService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        ReturnToSupplierPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mkw/return$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<ReturnToSupplier>> GetAsync(
        ReturnToSupplierGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<ReturnToSupplierGetResponse>(
            "b/anor/mxsx/mkw/return$export", filter, ProjectCode, cancellationToken);
        return new GetResult<ReturnToSupplier>
        {
            Items = response?.Return ?? [],
            Limits = response?.Limits
        };
    }
}