using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Marketing email to a segment of contacts
/// (<see href="https://postilon.com/docs/broadcasts"/>).</summary>
public sealed class Broadcasts : Resource
{
    internal Broadcasts(PostilonClient client) : base(client) { }

    /// <summary>Creates a draft: <c>name</c>, <c>from</c>, <c>reply_to</c>, <c>subject</c>,
    /// <c>preview_text</c>, <c>segment_id</c>, <c>topic_id</c>, <c>html</c> and <c>text</c>. With
    /// <c>send</c> set to <c>true</c> it is sent, or scheduled at <c>scheduled_at</c>, too.</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/broadcasts", fields, cancellationToken: cancellationToken);

    /// <summary>Newest first, without content. Takes <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/broadcasts", filter, cancellationToken);

    /// <summary>With <c>stats</c> once sent.</summary>
    public Task<JsonObject> GetAsync(string broadcastId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/broadcasts/{Id(broadcastId)}", cancellationToken: cancellationToken);

    /// <summary>Changes a draft or scheduled broadcast.</summary>
    public Task<JsonObject> UpdateAsync(string broadcastId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/broadcasts/{Id(broadcastId)}", fields, cancellationToken: cancellationToken);

    /// <summary>Deletes a draft, scheduled or canceled broadcast.</summary>
    public Task<JsonObject> DeleteAsync(string broadcastId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/broadcasts/{Id(broadcastId)}", cancellationToken: cancellationToken);

    /// <summary>Sends now, or with <c>scheduled_at</c> (RFC 3339, up to 30 days ahead) at that
    /// time.</summary>
    public Task<JsonObject> SendAsync(string broadcastId, object? fields = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/broadcasts/{Id(broadcastId)}/send", fields, cancellationToken: cancellationToken);

    /// <summary>Stops a scheduled broadcast, or the queued emails of a sent one.</summary>
    public Task<JsonObject> CancelAsync(string broadcastId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/broadcasts/{Id(broadcastId)}/cancel", cancellationToken: cancellationToken);

    /// <summary>Ends an A/B test early: the version, <c>a</c> to <c>d</c>, goes to the rest of the segment
    /// now.</summary>
    public Task<JsonObject> ChooseWinnerAsync(string broadcastId, string winner, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/broadcasts/{Id(broadcastId)}/winner", new { winner }, cancellationToken: cancellationToken);

    /// <summary>Copies the broadcast into a new draft.</summary>
    public Task<JsonObject> DuplicateAsync(string broadcastId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/broadcasts/{Id(broadcastId)}/duplicate", cancellationToken: cancellationToken);

    /// <summary>Sends a test to up to 5 addresses: <c>"to": ["you@acme.com"]</c>.</summary>
    public Task<JsonObject> TestAsync(string broadcastId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/broadcasts/{Id(broadcastId)}/test", fields, cancellationToken: cancellationToken);

    /// <summary>The broadcast's emails and their status. Takes <c>status</c>, <c>limit</c> and
    /// <c>offset</c>.</summary>
    public Task<JsonObject> ListRecipientsAsync(string broadcastId, object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/broadcasts/{Id(broadcastId)}/recipients", filter, cancellationToken);

    /// <summary><c>GET /v1/broadcasts/{id}/recipients/export.csv</c>: every email of the broadcast as CSV
    /// text, with when it was delivered, first opened and first clicked.</summary>
    public Task<string> ExportRecipientsCsvAsync(string broadcastId, CancellationToken cancellationToken = default) =>
        TextAsync($"/v1/broadcasts/{Id(broadcastId)}/recipients/export.csv", cancellationToken: cancellationToken);
}
