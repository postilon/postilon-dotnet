using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Endpoints that events are sent to, and their deliveries.</summary>
public sealed class Webhooks : Resource
{
    internal Webhooks(PostilonClient client) : base(client) { }

    /// <summary>The response's <c>signing_secret</c> is the key for <see cref="Webhook.VerifySignature"/>.</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/webhooks", fields, cancellationToken: cancellationToken);

    /// <summary>Takes <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/webhooks", filter, cancellationToken);

    /// <summary><c>GET /v1/webhooks/{webhookId}</c></summary>
    public Task<JsonObject> GetAsync(string webhookId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/webhooks/{Id(webhookId)}", cancellationToken: cancellationToken);

    /// <summary><c>PATCH /v1/webhooks/{webhookId}</c></summary>
    public Task<JsonObject> UpdateAsync(string webhookId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/webhooks/{Id(webhookId)}", fields, cancellationToken: cancellationToken);

    /// <summary><c>DELETE /v1/webhooks/{webhookId}</c></summary>
    public Task<JsonObject> DeleteAsync(string webhookId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/webhooks/{Id(webhookId)}", cancellationToken: cancellationToken);

    /// <summary>Sends a <c>webhook.test</c> event to the endpoint.</summary>
    public Task<JsonObject> TestAsync(string webhookId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/webhooks/{Id(webhookId)}/test", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/webhooks/events</c>: the event types an endpoint can subscribe to.</summary>
    public Task<JsonObject> ListEventTypesAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/webhooks/events", cancellationToken: cancellationToken);

    /// <summary>Recent deliveries, optionally of one endpoint (<c>webhook_id</c>) or with one
    /// <c>status</c>. Takes <c>webhook_id</c>, <c>status</c> (<c>pending</c>, <c>delivered</c> or
    /// <c>failed</c>), <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListDeliveriesAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/webhooks/deliveries", filter, cancellationToken);

    /// <summary>Queues the endpoint's failed deliveries again, the oldest first and at most 10,000 in one
    /// call; <c>queued</c> in the answer says how many. Test events stay failed.</summary>
    public Task<JsonObject> ReplayFailedAsync(string webhookId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/webhooks/{Id(webhookId)}/replay-failed", cancellationToken: cancellationToken);

    /// <summary>Gives the endpoint a new <c>signing_secret</c>. The old one signs too for
    /// <c>keep_old_hours</c> (0 to 24, 24 by default), so you can put the new one in place without refusing
    /// a request.</summary>
    public Task<JsonObject> RotateSecretAsync(string webhookId, object? fields = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/webhooks/{Id(webhookId)}/rotate-secret", fields, cancellationToken: cancellationToken);

    /// <summary>Sends a delivery again, as a new delivery.</summary>
    public Task<JsonObject> ReplayDeliveryAsync(string deliveryId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/webhooks/deliveries/{Id(deliveryId)}/replay", cancellationToken: cancellationToken);
}
