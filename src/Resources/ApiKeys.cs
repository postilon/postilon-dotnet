using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>API keys of the workspace. A key cannot create one that may do more than itself.</summary>
public sealed class ApiKeys : Resource
{
    internal ApiKeys(PostilonClient client) : base(client) { }

    /// <summary><c>POST /v1/api-keys</c>: <c>name</c>, and optionally <c>scope</c> (<c>full_access</c>,
    /// <c>sending_access</c>, or <c>custom</c> with <c>permissions</c> such as <c>{ "emails": "write",
    /// "domains": "read" }</c>), <c>environment</c> (<c>live</c> or <c>test</c>), <c>expires_in_days</c>,
    /// <c>domain_id</c> and <c>stream</c>. Returns <c>api_key</c> and <c>token</c>, the key itself, shown
    /// only this once.</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/api-keys", fields, cancellationToken: cancellationToken);

    /// <summary>Keys without their secret. Takes <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/api-keys", filter, cancellationToken);

    /// <summary>Stops the key until it is resumed.</summary>
    public Task<JsonObject> PauseAsync(string apiKeyId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/api-keys/{Id(apiKeyId)}/pause", cancellationToken: cancellationToken);

    /// <summary>Lets a paused key work again. A restricted key cannot resume one that may do
    /// more.</summary>
    public Task<JsonObject> ResumeAsync(string apiKeyId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/api-keys/{Id(apiKeyId)}/resume", cancellationToken: cancellationToken);

    /// <summary>Stops the key at once, for good; it stays listed as <c>revoked</c>.</summary>
    public Task<JsonObject> RevokeAsync(string apiKeyId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/api-keys/{Id(apiKeyId)}/revoke", cancellationToken: cancellationToken);

    /// <summary><c>DELETE /v1/api-keys/{apiKeyId}</c></summary>
    public Task<JsonObject> DeleteAsync(string apiKeyId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/api-keys/{Id(apiKeyId)}", cancellationToken: cancellationToken);
}
