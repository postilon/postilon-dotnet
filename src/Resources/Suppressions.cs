using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Addresses that are not sent to, such as after a bounce.</summary>
public sealed class Suppressions : Resource
{
    internal Suppressions(PostilonClient client) : base(client) { }

    /// <summary>Takes <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/suppressions", filter, cancellationToken);

    /// <summary><c>email_address</c>, with optional <c>reason</c> (default <c>manual</c>) and <c>stream</c>
    /// (left out: every stream).</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/suppressions", fields, cancellationToken: cancellationToken);

    /// <summary>Removes a suppression (<c>sup_…</c>), so the address can be sent to again.</summary>
    public Task<JsonObject> DeleteAsync(string suppressionId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/suppressions/{Id(suppressionId)}", cancellationToken: cancellationToken);
}
