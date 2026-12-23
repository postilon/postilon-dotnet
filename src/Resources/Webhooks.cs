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

    /// <summary>Recent deliveries, optionally of one endpoint (<c>webhook_id</c>). Takes <c>webhook_id</c>,
    /// <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListDeliveriesAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/webhooks/deliveries", filter, cancellationToken);

    /// <summary>Sends a delivery again, as a new delivery.</summary>
    public Task<JsonObject> ReplayDeliveryAsync(string deliveryId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/webhooks/deliveries/{Id(deliveryId)}/replay", cancellationToken: cancellationToken);
}
