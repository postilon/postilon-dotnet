using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Email received on an inbound domain
/// (<see href="https://postilon.com/docs/inbound"/>).</summary>
public sealed class Inbound : Resource
{
    internal Inbound(PostilonClient client) : base(client) { }

    /// <summary><c>GET /v1/inbound</c>, newest first; <c>q</c> searches the subject, sender and recipient.
    /// Takes <c>q</c>, <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/inbound", filter, cancellationToken);

    /// <summary><c>GET /v1/inbound/{id}</c>, with its headers.</summary>
    public Task<JsonObject> GetAsync(string inboundId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/inbound/{Id(inboundId)}", cancellationToken: cancellationToken);

    /// <summary>Attachment <c>index</c> (from 0, as in <c>attachments</c>).</summary>
    public Task<byte[]> AttachmentAsync(string inboundId, int index, CancellationToken cancellationToken = default) =>
        DownloadAsync($"/v1/inbound/{Id(inboundId)}/attachments/{index}", cancellationToken: cancellationToken);

    /// <summary>The message as received (RFC 5322).</summary>
    public Task<byte[]> RawAsync(string inboundId, CancellationToken cancellationToken = default) =>
        DownloadAsync($"/v1/inbound/{Id(inboundId)}/raw", cancellationToken: cancellationToken);

    /// <summary><c>POST /v1/inbound/{id}/forward</c>: sends the email on, with its attachments, to
    /// <c>to</c> (an address or a list); answers go to its sender. <c>from</c> is an address on a verified
    /// domain; by default the address that received the email, under its sender's name. Needs a live key.
    /// <paramref name="idempotencyKey"/> is sent as the <c>Idempotency-Key</c> header.</summary>
    public Task<JsonObject> ForwardAsync(string inboundId, object fields, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/inbound/{Id(inboundId)}/forward", fields, idempotencyKey, cancellationToken);
}
