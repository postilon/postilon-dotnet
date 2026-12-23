using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Groups of contacts that broadcasts go to
/// (<see href="https://postilon.com/docs/audience#segments"/>).</summary>
public sealed class Segments : Resource
{
    internal Segments(PostilonClient client) : base(client) { }

    /// <summary><c>name</c>, and <c>conditions</c> for a dynamic segment, which holds the contacts that
    /// meet them: <c>{ "type": "rule", "field": "contact.properties.plan", "operator": "eq", "value": "pro"
    /// }</c>.</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/segments", fields, cancellationToken: cancellationToken);

    /// <summary>Every segment, with its <c>contact_count</c>, in one list.</summary>
    public Task<JsonObject> ListAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/segments", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/segments/{segmentId}</c></summary>
    public Task<JsonObject> GetAsync(string segmentId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/segments/{Id(segmentId)}", cancellationToken: cancellationToken);

    /// <summary>How many contacts meet <c>conditions</c> now (<c>contact_count</c>), without creating a
    /// segment.</summary>
    public Task<JsonObject> PreviewAsync(object conditions, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/segments/preview", new { conditions }, cancellationToken: cancellationToken);

    /// <summary>Renames the segment, or replaces a dynamic segment's <c>conditions</c>.</summary>
    public Task<JsonObject> UpdateAsync(string segmentId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/segments/{Id(segmentId)}", fields, cancellationToken: cancellationToken);

    /// <summary>Deletes the segment; its contacts stay.</summary>
    public Task<JsonObject> DeleteAsync(string segmentId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/segments/{Id(segmentId)}", cancellationToken: cancellationToken);

    /// <summary>The segment's contacts, newest first. Takes <c>q</c>, <c>limit</c> and
    /// <c>offset</c>.</summary>
    public Task<JsonObject> ListContactsAsync(string segmentId, object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/segments/{Id(segmentId)}/contacts", filter, cancellationToken);
}
