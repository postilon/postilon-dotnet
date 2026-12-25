using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Sending email, and the emails sent.</summary>
public sealed class Emails : Resource
{
    internal Emails(PostilonClient client) : base(client) { }

    /// <summary><c>POST /v1/emails</c>. <paramref name="idempotencyKey"/> is sent as the <c>Idempotency-Key</c> header:
    /// a retry with the same key and body returns the original response instead of sending again. Without
    /// <c>stream</c>, the email goes in the API key's stream, else <c>transactional</c>.</summary>
    public Task<JsonObject> SendAsync(object fields, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/emails", fields, idempotencyKey, cancellationToken);

    /// <summary><c>POST /v1/emails/batch</c>: a list of up to 1,000 whole emails, each with its own
    /// <c>from</c>, <c>to</c>, content and <c>scheduled_at</c> (as Resend's batch send, without
    /// <c>attachments</c>), or shared content with a <c>batch</c> of recipients. One email that cannot be
    /// sent refuses the whole batch; with <paramref name="batchValidation"/> <c>"permissive"</c> it is left
    /// out and listed in the answer's <c>errors</c> instead. <paramref name="idempotencyKey"/> covers the
    /// whole batch.</summary>
    public Task<JsonObject> SendBatchAsync(object emails, string? idempotencyKey = null, string? batchValidation = null, CancellationToken cancellationToken = default) =>
        Client.JsonAsync(HttpMethod.Post, "/v1/emails/batch", emails,
            [new("Idempotency-Key", idempotencyKey), new("X-Batch-Validation", batchValidation)], cancellationToken);

    /// <summary><c>GET /v1/emails/{id}</c>, with its events.</summary>
    public Task<JsonObject> GetAsync(string emailId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/emails/{Id(emailId)}", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/emails</c>, newest first. Takes <c>limit</c>, <c>offset</c>, <c>status</c>,
    /// <c>q</c> (searches the subject, ID, sender and recipients), <c>source</c> (<c>api</c> or
    /// <c>smtp</c>), <c>stream</c>, <c>api_key_id</c> (emails sent with this API key), <c>days</c>, or
    /// <c>from</c> and <c>to</c> (<c>YYYY-MM-DD</c>, in the time zone <c>tz</c>), <c>tag</c>
    /// (<c>name:value</c>, or a name) and <c>template_id</c>.</summary>
    public Task<JsonObject> ListAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/emails", filter, cancellationToken);

    /// <summary><c>GET /v1/emails/events</c>: the events of all emails, oldest first, for copying them into
    /// a warehouse. Takes <c>after</c> (the <c>next_cursor</c> of the page before), <c>type</c> (such as
    /// <c>email.delivered,email.bounced</c>), <c>since</c> (RFC 3339) and <c>limit</c> (100 by default, at
    /// most 1000). An event is listed about a minute after it was recorded.</summary>
    public Task<JsonObject> ListEventsAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/emails/events", filter, cancellationToken);

    /// <summary><c>PATCH /v1/emails/{id}</c>: moves a scheduled email to a new <c>scheduled_at</c> in the
    /// future (<c>400 invalid_scheduled_at</c> otherwise), and adds an <c>email.rescheduled</c> event.
    /// Fails with <c>409 cannot_reschedule</c> once it is no longer <c>scheduled</c>.</summary>
    public Task<JsonObject> UpdateAsync(string emailId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/emails/{Id(emailId)}", fields, cancellationToken: cancellationToken);

    /// <summary><c>POST /v1/emails/{id}/cancel</c>: a queued or scheduled email; fails with <c>409
    /// cannot_cancel</c> once delivery started.</summary>
    public Task<JsonObject> CancelAsync(string emailId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/emails/{Id(emailId)}/cancel", cancellationToken: cancellationToken);

    /// <summary><c>POST /v1/emails/{id}/resend</c>: sends an email again, as a new email with the same
    /// content, to the same people or to those in <c>to</c>. For email sent through the API or SMTP whose
    /// content is still stored; fails with <c>409 cannot_resend</c> while it waits to be sent.
    /// <paramref name="idempotencyKey"/> is sent as the <c>Idempotency-Key</c> header.</summary>
    public Task<JsonObject> ResendAsync(
        string emailId, object? fields = null, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/emails/{Id(emailId)}/resend", fields, idempotencyKey, cancellationToken);

    /// <summary><c>POST /v1/emails/check</c>: looks for problems in an email without sending it, and opens
    /// its links. Takes <c>from</c>, <c>subject</c>, <c>html</c> and <c>text</c>. At most 20 a
    /// minute.</summary>
    public Task<JsonObject> CheckAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/emails/check", fields, cancellationToken: cancellationToken);

    /// <summary><c>POST /v1/emails/validate</c>: whether mail to an address is likely to arrive, without
    /// sending any: <c>result</c> is <c>deliverable</c>, <c>risky</c> or <c>undeliverable</c>, with a
    /// <c>reason</c>. 40 credits per address, for workspaces with a paid plan; at most 10 a
    /// second.</summary>
    public Task<JsonObject> ValidateAsync(string email, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/emails/validate", new { email }, cancellationToken: cancellationToken);

    /// <summary><c>POST /v1/emails/validate/batch</c>: <c>validate</c> for 1 to 100 addresses at once, about
    /// 10 a second: <c>data</c> in the order of the request, and <c>credits_used</c>. Credits for all are
    /// needed at the start; an address listed twice costs once, and one without an answer
    /// (<c>unknown</c>) nothing.</summary>
    public Task<JsonObject> ValidateBatchAsync(IEnumerable<string> emails, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/emails/validate/batch", new { emails }, cancellationToken: cancellationToken);

    /// <summary><c>POST /v1/emails/{id}/share</c>: a link (<c>url</c>) that shows the email to anyone who
    /// has it, until <c>expires_at</c>, 48 hours later. It cannot be taken back, so do not share an email
    /// with a password reset link or a code in it.</summary>
    public Task<JsonObject> ShareAsync(string emailId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/emails/{Id(emailId)}/share", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/emails/export.csv</c>: the workspace's emails as CSV text, newest first; all of
    /// them, or those the filters of <c>list</c> match (without <c>limit</c> and <c>offset</c>).</summary>
    public Task<string> ExportCsvAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        TextAsync("/v1/emails/export.csv", filter, cancellationToken);
}
