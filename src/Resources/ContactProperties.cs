using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>The workspace's own contact fields
/// (<see href="https://postilon.com/docs/audience#properties"/>).</summary>
public sealed class ContactProperties : Resource
{
    internal ContactProperties(PostilonClient client) : base(client) { }

    /// <summary><c>key</c> (letters, digits and underscores), <c>type</c> (<c>string</c>, <c>number</c> or
    /// <c>boolean</c>) and an optional <c>fallback_value</c>.</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/contact-properties", fields, cancellationToken: cancellationToken);

    /// <summary>Every property, in one list.</summary>
    public Task<JsonObject> ListAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/contact-properties", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/contact-properties/{propertyId}</c></summary>
    public Task<JsonObject> GetAsync(string propertyId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/contact-properties/{Id(propertyId)}", cancellationToken: cancellationToken);

    /// <summary>Changes the <c>fallback_value</c>.</summary>
    public Task<JsonObject> UpdateAsync(string propertyId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/contact-properties/{Id(propertyId)}", fields, cancellationToken: cancellationToken);

    /// <summary>Deletes the property and every contact's value for it.</summary>
    public Task<JsonObject> DeleteAsync(string propertyId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/contact-properties/{Id(propertyId)}", cancellationToken: cancellationToken);
}
