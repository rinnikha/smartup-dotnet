using SmartUp.Api.Client;
using SmartUp.Api.Models.Common;
using SmartUp.Api.Models.References;

namespace SmartUp.Api.Services.References;

public class WorkspaceService
{
    private readonly ApiClient _client;
    private const string ProjectCode = "anor";

    public WorkspaceService(ApiClient client) => _client = client;

    public async Task<GetResult<Workspace>> GetAsync(
        WorkspaceGetFilter filter,
        CancellationToken cancellationToken = default)
    {
        var response = await _client.PostAsync<WorkspaceGetResponse>(
            "b/anor/mxsx/mrf/room$export", filter, ProjectCode, cancellationToken);
        return new GetResult<Workspace>
        {
            Items = response?.Room ?? [],
            Limits = response?.Limits
        };
    }
}