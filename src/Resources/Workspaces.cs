using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>The workspace of the API key.</summary>
public sealed class Workspaces : Resource
{
    internal Workspaces(PostilonClient client) : base(client) { }

    /// <summary><c>GET /v1/workspaces/usage</c>: <c>domains</c>, <c>domains_limit</c> (<c>-1</c> for no
    /// limit), <c>api_rate_limit</c> (requests per second), <c>members</c> and <c>invited</c>.</summary>
    public Task<JsonObject> UsageAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/workspaces/usage", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/workspaces/audit-log</c>: who changed what, and who signed in, newest first;
    /// kept for a year. Needs a key with the scope <c>custom</c> and the permission <c>audit_log: read</c>,
    /// which an Owner or Admin makes in the dashboard. @param params <c>type</c> (the part of the action
    /// before the dot), <c>actor</c> (a user ID, or <c>api</c>), <c>days</c> (1, 7, 30, 90 or 365),
    /// <c>from</c>, <c>to</c>, <c>tz</c>, <c>limit</c> and <c>offset</c></summary>
    public Task<JsonObject> ListAuditLogAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/workspaces/audit-log", filter, cancellationToken);
}
