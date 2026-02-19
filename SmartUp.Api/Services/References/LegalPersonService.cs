using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Services.References;

public class LegalPersonService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public LegalPersonService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        LegalPersonPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mr/legal_person$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<LegalPerson>> GetAsync(
        LegalPersonGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<LegalPersonGetResponse>(
            "b/anor/mxsx/mr/legal_person$export", filter, ProjectCode, cancellationToken);
        return new GetResult<LegalPerson>
        {
            Items = response?.LegalPerson ?? [],
            Limits = response?.Limits
        };
    }
}