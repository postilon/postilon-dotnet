using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Mailboxes on an inbound domain, with threads to read, label and answer
/// (<see href="https://postilon.com/docs/inboxes"/>). <c>inboxId</c> is the inbox's ID (<c>ibx_…</c>) or
/// its address.</summary>
public sealed class Inboxes : Resource
{
    internal Inboxes(PostilonClient client) : base(client) { }

    /// <summary><c>email_address</c> (on an inbound domain), with optional <c>name</c> and
    /// <c>from_name</c>.</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/inboxes", fields, cancellationToken: cancellationToken);

    /// <summary>Every inbox, newest first, in one list.</summary>
    public Task<JsonObject> ListAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/inboxes", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/inboxes/{inboxId}</c></summary>
    public Task<JsonObject> GetAsync(string inboxId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/inboxes/{Id(inboxId)}", cancellationToken: cancellationToken);

    /// <summary>Changes <c>name</c> or <c>from_name</c> (<c>""</c> removes it).</summary>
    public Task<JsonObject> UpdateAsync(string inboxId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/inboxes/{Id(inboxId)}", fields, cancellationToken: cancellationToken);

    /// <summary>Deletes the inbox with its threads and labels.</summary>
    public Task<JsonObject> DeleteAsync(string inboxId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/inboxes/{Id(inboxId)}", cancellationToken: cancellationToken);

    /// <summary><c>POST /v1/inboxes/{inbox_id}/emails</c>: sends a new email from the inbox, starting a
    /// thread: <c>to</c>, <c>cc</c>, <c>bcc</c>, <c>subject</c>, <c>html</c> or <c>text</c>,
    /// <c>attachments</c>. Needs a live key. <paramref name="idempotencyKey"/> is sent as the <c>Idempotency-Key</c>
    /// header.</summary>
    public Task<JsonObject> SendAsync(string inboxId, object fields, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/inboxes/{Id(inboxId)}/emails", fields, idempotencyKey, cancellationToken);

    /// <summary>Threads, most recently active first. Takes <c>folders</c> (comma-separated, default
    /// <c>inbox</c>), <c>labels</c> (comma-separated label IDs), <c>read</c> (<c>true</c> or <c>false</c>),
    /// <c>assignee</c> (a member's email address, or <c>none</c>), <c>q</c>, <c>limit</c> and
    /// <c>offset</c>.</summary>
    public Task<JsonObject> ListThreadsAsync(string inboxId, object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/inboxes/{Id(inboxId)}/threads", filter, cancellationToken);

    /// <summary>Like <see cref="ListThreadsAsync"/>, with the search in <c>query</c>: it matches the subject, the
    /// addresses and the text of the messages.</summary>
    public Task<JsonObject> SearchThreadsAsync(string inboxId, object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/inboxes/{Id(inboxId)}/threads/search", filter, cancellationToken);

    /// <summary><c>GET /v1/inboxes/{inboxId}/threads/{threadId}</c></summary>
    public Task<JsonObject> GetThreadAsync(string inboxId, string threadId, CancellationToken cancellationToken = default) =>
        FetchAsync(ThreadPath(inboxId, threadId), cancellationToken: cancellationToken);

    /// <summary>Marks it read or unread with <c>read</c>, moves it with <c>folder</c> (<c>inbox</c>,
    /// <c>archive</c>, <c>spam</c> or <c>trash</c>), or assigns it with <c>assignee_email</c> (an active
    /// member's; <c>null</c> for nobody).</summary>
    public Task<JsonObject> UpdateThreadAsync(string inboxId, string threadId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", ThreadPath(inboxId, threadId), fields, cancellationToken: cancellationToken);

    /// <summary>Moves the thread to the trash.</summary>
    public Task<JsonObject> DeleteThreadAsync(string inboxId, string threadId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", ThreadPath(inboxId, threadId), cancellationToken: cancellationToken);

    /// <summary>The thread's messages, oldest first, with their content.</summary>
    public Task<JsonObject> ListThreadEmailsAsync(string inboxId, string threadId, CancellationToken cancellationToken = default) =>
        FetchAsync($"{ThreadPath(inboxId, threadId)}/emails", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/inboxes/{inboxId}/threads/{threadId}/emails/{emailId}</c></summary>
    public Task<JsonObject> GetThreadEmailAsync(string inboxId, string threadId, string emailId, CancellationToken cancellationToken = default) =>
        FetchAsync($"{ThreadPath(inboxId, threadId)}/emails/{Id(emailId)}", cancellationToken: cancellationToken);

    /// <summary>Replies to a message of the thread: <c>html</c> or <c>text</c>, and optionally
    /// <c>subject</c>, <c>cc</c>, <c>bcc</c>, <c>reply_all</c> and <c>attachments</c>. Needs a live key.
    /// <paramref name="idempotencyKey"/> is sent as the <c>Idempotency-Key</c> header.</summary>
    public Task<JsonObject> ReplyAsync(string inboxId, string threadId, string emailId, object fields, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"{ThreadPath(inboxId, threadId)}/emails/{Id(emailId)}/reply", fields, idempotencyKey, cancellationToken);

    /// <summary>Sends a message of the thread on, with its attachments: <c>to</c>, and optionally
    /// <c>cc</c>, <c>bcc</c>, <c>subject</c>, a note in <c>html</c> or <c>text</c>, and more
    /// <c>attachments</c>. Needs a live key. <paramref name="idempotencyKey"/> is sent as the <c>Idempotency-Key</c>
    /// header.</summary>
    public Task<JsonObject> ForwardAsync(string inboxId, string threadId, string emailId, object fields, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"{ThreadPath(inboxId, threadId)}/emails/{Id(emailId)}/forward", fields, idempotencyKey, cancellationToken);

    /// <summary>Saves an email to send later: <c>to</c>, <c>cc</c>, <c>bcc</c>, <c>subject</c>, <c>html</c>
    /// or <c>text</c>. With <c>thread_id</c> and <c>reply_to_email_id</c> it answers that message,
    /// <c>reply_all</c> too; a message has one draft at a time, so asking for a second returns the
    /// first.</summary>
    public Task<JsonObject> CreateDraftAsync(string inboxId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/inboxes/{Id(inboxId)}/drafts", fields, cancellationToken: cancellationToken);

    /// <summary>Drafts, last changed first. Takes <c>thread_id</c>, <c>limit</c> and
    /// <c>offset</c>.</summary>
    public Task<JsonObject> ListDraftsAsync(string inboxId, object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/inboxes/{Id(inboxId)}/drafts", filter, cancellationToken);

    /// <summary><c>GET /v1/inboxes/{inboxId}/drafts/{draftId}</c></summary>
    public Task<JsonObject> GetDraftAsync(string inboxId, string draftId, CancellationToken cancellationToken = default) =>
        FetchAsync(DraftPath(inboxId, draftId), cancellationToken: cancellationToken);

    /// <summary>Changes the fields given; <c>html</c> or <c>text</c> replaces both.</summary>
    public Task<JsonObject> UpdateDraftAsync(string inboxId, string draftId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", DraftPath(inboxId, draftId), fields, cancellationToken: cancellationToken);

    /// <summary>Discards the draft.</summary>
    public Task<JsonObject> DeleteDraftAsync(string inboxId, string draftId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", DraftPath(inboxId, draftId), cancellationToken: cancellationToken);

    /// <summary>Sends the draft, which is then gone. Needs a live key. A draft is sent once: sending it again
    /// returns the same email. With <paramref name="expectedUpdatedAt"/>, its <c>updated_at</c> as you last
    /// read it, a draft changed since then is not sent (<c>409 draft_changed</c>).</summary>
    public Task<JsonObject> SendDraftAsync(string inboxId, string draftId, string? expectedUpdatedAt = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"{DraftPath(inboxId, draftId)}/send",
            expectedUpdatedAt is null ? null : new { expected_updated_at = expectedUpdatedAt }, cancellationToken: cancellationToken);

    /// <summary>Attaches a file, up to 20 to a draft, and returns the draft: <c>filename</c> and
    /// <c>content</c> in Base64, with a <c>content_type</c> or, for an inline image, a
    /// <c>content_id</c>.</summary>
    public Task<JsonObject> AddDraftAttachmentAsync(string inboxId, string draftId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"{DraftPath(inboxId, draftId)}/attachments", fields, cancellationToken: cancellationToken);

    /// <summary>Removes a file from the draft and returns the draft.</summary>
    public Task<JsonObject> DeleteDraftAttachmentAsync(string inboxId, string draftId, string attachmentId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"{DraftPath(inboxId, draftId)}/attachments/{Id(attachmentId)}", cancellationToken: cancellationToken);

    /// <summary>Adds labels to the thread: <c>"labels": ["lbl_…"]</c>.</summary>
    public Task<JsonObject> AddThreadLabelsAsync(string inboxId, string threadId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"{ThreadPath(inboxId, threadId)}/labels", fields, cancellationToken: cancellationToken);

    /// <summary>Replaces the thread's labels: <c>"labels": ["lbl_…"]</c> (<c>[]</c> clears them).</summary>
    public Task<JsonObject> SetThreadLabelsAsync(string inboxId, string threadId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PUT", $"{ThreadPath(inboxId, threadId)}/labels", fields, cancellationToken: cancellationToken);

    /// <summary><c>DELETE /v1/inboxes/{inboxId}/threads/{threadId}/labels/{labelId}</c></summary>
    public Task<JsonObject> RemoveThreadLabelAsync(string inboxId, string threadId, string labelId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"{ThreadPath(inboxId, threadId)}/labels/{Id(labelId)}", cancellationToken: cancellationToken);

    /// <summary>The inbox's labels, oldest first, in one list.</summary>
    public Task<JsonObject> ListLabelsAsync(string inboxId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/inboxes/{Id(inboxId)}/labels", cancellationToken: cancellationToken);

    /// <summary><c>name</c>, and <c>color</c> as <c>#RRGGBB</c> (picked for you when left out).</summary>
    public Task<JsonObject> CreateLabelAsync(string inboxId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/inboxes/{Id(inboxId)}/labels", fields, cancellationToken: cancellationToken);

    /// <summary><c>PATCH /v1/inboxes/{inboxId}/labels/{labelId}</c></summary>
    public Task<JsonObject> UpdateLabelAsync(string inboxId, string labelId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/inboxes/{Id(inboxId)}/labels/{Id(labelId)}", fields, cancellationToken: cancellationToken);

    /// <summary>Deletes the label; it leaves every thread.</summary>
    public Task<JsonObject> DeleteLabelAsync(string inboxId, string labelId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/inboxes/{Id(inboxId)}/labels/{Id(labelId)}", cancellationToken: cancellationToken);

    private static string DraftPath(string inboxId, string draftId) => $"/v1/inboxes/{Id(inboxId)}/drafts/{Id(draftId)}";

    private static string ThreadPath(string inboxId, string threadId) => $"/v1/inboxes/{Id(inboxId)}/threads/{Id(threadId)}";
}
