using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Services.References;

public class NaturalPersonService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public NaturalPersonService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        NaturalPersonPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mr/natural_person$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<NaturalPerson>> GetAsync(
        NaturalPersonGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<NaturalPersonGetResponse>(
            "b/anor/mxsx/mr/natural_person$export", filter, ProjectCode, cancellationToken);
        return new GetResult<NaturalPerson>
        {
            Items = response?.NaturalPerson ?? [],
            Limits = response?.Limits
        };
    }
}