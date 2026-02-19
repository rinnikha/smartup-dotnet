using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Services.References;

public class PersonGroupService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public PersonGroupService(ApiClient client) => _client = client;

    public async Task<PostResponse?> PostAsync(
        PersonGroupPostRequest request,
        CancellationToken cancellationToken = default)
        => await _client.PostAsync<PostResponse>(
            "b/anor/mxsx/mr/person_group$import", request, ProjectCode, cancellationToken);

    public async Task<GetResult<PersonGroup>> GetAsync(
        PersonGroupGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<PersonGroupGetResponse>(
            "b/anor/mxsx/mr/person_group$export", filter, ProjectCode, cancellationToken);
        return new GetResult<PersonGroup>
        {
            Items = response?.PersonGroup ?? [],
            Limits = response?.Limits
        };
    }
}