using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Custom events that start automations (<see href="https://postilon.com/docs/automations"/>). An
/// event is named by its ID or name.</summary>
public sealed class Events : Resource
{
    internal Events(PostilonClient client) : base(client) { }

    /// <summary><c>POST /v1/events/send</c>: <c>event</c>, <c>email</c> or <c>contact_id</c>, and
    /// <c>payload</c>; every active automation triggered by the event starts a run. <paramref name="idempotencyKey"/>
    /// is sent as the <c>Idempotency-Key</c> header: for 24 hours, the same key for the same event and
    /// contact starts nothing more.</summary>
    public Task<JsonObject> SendAsync(object fields, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/events/send", fields, idempotencyKey, cancellationToken);

    /// <summary>Adds an event: <c>name</c>, with an optional <c>schema</c>.</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/events", fields, cancellationToken: cancellationToken);

    /// <summary>Every event, with <c>received_30d</c> and <c>last_received_at</c>, in one list.</summary>
    public Task<JsonObject> ListAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/events", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/events/{event}</c></summary>
    public Task<JsonObject> GetAsync(string eventId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/events/{Id(eventId)}", cancellationToken: cancellationToken);

    /// <summary>Replaces the event's <c>schema</c>.</summary>
    public Task<JsonObject> UpdateAsync(string eventId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/events/{Id(eventId)}", fields, cancellationToken: cancellationToken);

    /// <summary><c>DELETE /v1/events/{event}</c></summary>
    public Task<JsonObject> DeleteAsync(string eventId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/events/{Id(eventId)}", cancellationToken: cancellationToken);
}
