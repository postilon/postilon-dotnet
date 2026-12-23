using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>The kinds of email contacts subscribe to or leave
/// (<see href="https://postilon.com/docs/audience#topics"/>).</summary>
public sealed class Topics : Resource
{
    internal Topics(PostilonClient client) : base(client) { }

    /// <summary><c>name</c>, <c>description</c>, <c>default_subscription</c> (<c>opt_in</c> or
    /// <c>opt_out</c>, cannot change later) and <c>visibility</c> (<c>public</c> or
    /// <c>private</c>).</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/topics", fields, cancellationToken: cancellationToken);

    /// <summary>Every topic, in one list.</summary>
    public Task<JsonObject> ListAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/topics", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/topics/{topicId}</c></summary>
    public Task<JsonObject> GetAsync(string topicId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/topics/{Id(topicId)}", cancellationToken: cancellationToken);

    /// <summary><c>PATCH /v1/topics/{topicId}</c></summary>
    public Task<JsonObject> UpdateAsync(string topicId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/topics/{Id(topicId)}", fields, cancellationToken: cancellationToken);

    /// <summary><c>DELETE /v1/topics/{topicId}</c></summary>
    public Task<JsonObject> DeleteAsync(string topicId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/topics/{Id(topicId)}", cancellationToken: cancellationToken);
}
