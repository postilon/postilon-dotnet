using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Sending streams keep kinds of email apart, such as receipts and password resets, each with its
/// own suppressions. <c>transactional</c> is the default stream and cannot be changed or deleted.</summary>
public sealed class Streams : Resource
{
    internal Streams(PostilonClient client) : base(client) { }

    /// <summary>Every stream, in one list.</summary>
    public Task<JsonObject> ListAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/streams", cancellationToken: cancellationToken);

    /// <summary><c>name</c> is 1 to 32 lowercase letters, digits or hyphens; <c>description</c> is
    /// optional.</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/streams", fields, cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/streams/{name}</c></summary>
    public Task<JsonObject> GetAsync(string name, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/streams/{Id(name)}", cancellationToken: cancellationToken);

    /// <summary>Changes the <c>description</c>.</summary>
    public Task<JsonObject> UpdateAsync(string name, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/streams/{Id(name)}", fields, cancellationToken: cancellationToken);

    /// <summary>Fails with <c>409 stream_in_use</c> while an active API key sends in the stream.</summary>
    public Task<JsonObject> DeleteAsync(string name, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/streams/{Id(name)}", cancellationToken: cancellationToken);
}
