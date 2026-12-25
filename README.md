# Postilon

.NET client for the [Postilon](https://postilon.com) transactional email API. .NET 8 or later, no dependencies.

Full API documentation: [postilon.com/docs](https://postilon.com/docs).

## Install

```bash
dotnet add package Postilon
```

## Send an email

Create an API key in the dashboard under **API Keys**, and keep it in an environment variable.

```csharp
using Postilon;

var postilon = new PostilonClient(Environment.GetEnvironmentVariable("POSTILON_API_KEY")!);

var email = await postilon.Emails.SendAsync(new
{
    from = "Acme <hello@acme.com>",
    to = "jane@example.com",
    subject = "Your sign-in code",
    html = "<p>Your code is <strong>482913</strong>.</p>",
    text = "Your code is 482913.",
});
Console.WriteLine((string?)email["id"]); // "msg_…"
```

Fields have the API's own names. Give them as an anonymous object, a dictionary, a `JsonObject` or a class of yours, whose property names are sent in snake case (`ReplyTo` as `reply_to`). `SendAsync` takes every field of [`POST /v1/emails`](https://postilon.com/docs/sending): `cc`, `bcc`, `reply_to` (one address or a list), `headers`, `tags`, `attachments`, `template_id` with `variables` or, as in Resend, `template` with an `id` and `variables`, `scheduled_at` and `stream`.

Methods return the JSON answer as a `System.Text.Json.Nodes.JsonObject`: `(string?)email["id"]`, or `email.Deserialize<T>()` for a class of yours. Every method takes a `CancellationToken` as its last argument.

Make one client and share it between threads. In ASP.NET Core:

```csharp
builder.Services.AddSingleton(new PostilonClient(builder.Configuration["Postilon:ApiKey"]!));
```

Clients share one `HttpClient` with a timeout of 30 seconds. `new PostilonClient(key, httpClient)` uses yours, for a proxy or another timeout.

## Test keys

`ps_test_…` keys are for development: emails are accepted, rendered and reported like real ones, but nothing is delivered and nothing counts toward your plan, and any `from` address works. `ps_live_…` keys send real mail from a [verified domain](https://postilon.com/docs/domains).

## Idempotency

Pass an idempotency key, such as the order or event ID the email is for, so a retried request never sends twice:

```csharp
await postilon.Emails.SendAsync(
    new { from = "billing@acme.com", to = "jane@example.com", subject = "Receipt for order #123", text = "Thanks." },
    idempotencyKey: "receipt-order-123");
```

A retry with the same key and body returns the original response. The same key with a different body fails with `409 idempotency_key_reused`, so use one key per email.

## Errors

When the API answers with an error, the call throws a `PostilonException` with the HTTP status, the code and the message ([list of codes](https://postilon.com/docs/errors)). A network failure throws .NET's `HttpRequestException`, and a timeout its `TaskCanceledException`. The client never sends an email again by itself.

```csharp
try
{
    await postilon.Emails.SendAsync(new { from = "hello@acme.com", to = "jane@example.com", subject = "Hi", text = "Hi" });
}
catch (PostilonException e) when (e.Code == "rate_limit_exceeded")
{
    // e.RateLimitReset is when the window resets, or null
}
catch (PostilonException e)
{
    Console.Error.WriteLine($"{e.Status} {e.Code}: {e.Message}"); // 403 domain_not_verified: …
}
```

## Batch and scheduling

`SendBatchAsync` sends up to 1,000 emails in one request, by default all or nothing. Give a list of emails, or shared content with a `batch` of recipients:

```csharp
var result = await postilon.Emails.SendBatchAsync(
    new object[]
    {
        new { from = "Acme <hello@acme.com>", to = "jane@example.com", subject = "Your receipt", html = "<p>Thanks.</p>" },
        new { from = "Acme <news@acme.com>", to = "omar@example.com", template_id = "tmpl_…", scheduled_at = "tomorrow at 9am" },
    },
    idempotencyKey: "receipts-2026-12-24",
    batchValidation: "permissive"); // leaves out an email that fails a check and sends the others
var sent = result["data"]; // an id per accepted email
var refused = result["errors"]; // the index and message of those left out
```

`scheduled_at` is a `DateTimeOffset` or a phrase such as `"in 1 hour"`, at most 30 days ahead. `Emails.UpdateAsync(id, new { scheduled_at = … })` moves a scheduled email and `Emails.CancelAsync(id)` cancels it.

## Attachments

A `byte[]` is sent in Base64, as the API takes files:

```csharp
var file = await postilon.Files.UploadAsync(new
{
    filename = "terms.pdf",
    content_type = "application/pdf",
    content = await File.ReadAllBytesAsync("terms.pdf"),
});

await postilon.Emails.SendAsync(new
{
    from = "Acme <hello@acme.com>",
    to = "jane@example.com",
    subject = "Welcome",
    html = "<img src=\"cid:logo\" alt=\"Acme\">",
    attachments = new object[]
    {
        new { file_id = (string?)file["id"] },
        new { filename = "logo.png", content_type = "image/png", content = await File.ReadAllBytesAsync("logo.png"), content_id = "logo" },
    },
});
```

An attachment can also be the public URL of a file: `new { path = "https://acme.com/terms.pdf" }`.

## Verify webhooks

Each webhook request carries `X-Postilon-Signature: t=<unix>,v1=<hex>`. Verify it against the **raw** body, before any JSON parsing, with the endpoint's signing secret (`whsec_…`, returned when the endpoint is created). Signatures older than 5 minutes are refused; a `TimeSpan` as the last argument changes that. In ASP.NET Core:

```csharp
app.MapPost("/webhooks/postilon", async (HttpRequest request) =>
{
    using var body = new MemoryStream();
    await request.Body.CopyToAsync(body);
    var secret = Environment.GetEnvironmentVariable("POSTILON_WEBHOOK_SECRET");
    if (!Webhook.VerifySignature(body.ToArray(), request.Headers["X-Postilon-Signature"], secret))
    {
        return Results.BadRequest();
    }
    var webhookEvent = JsonNode.Parse(body.ToArray())!;
    // (string?)webhookEvent["type"] is "email.bounced", …; webhookEvent["data"] has the email
    return Results.Ok();
});
```

Answer with a `2xx` within 8 seconds and do slow work afterwards. Events can arrive more than once and out of order, so use the event's `id` to ignore duplicates. See [Webhooks](https://postilon.com/docs/webhooks).

## Resources

| Resource | Methods |
| --- | --- |
| `Emails` | `SendAsync(fields, idempotencyKey)`, `SendBatchAsync(emails, idempotencyKey, batchValidation)`, `GetAsync(emailId)`, `ListAsync(filter)`, `ListEventsAsync(filter)`, `UpdateAsync(emailId, fields)`, `CancelAsync(emailId)`, `ResendAsync(emailId, fields, idempotencyKey)` ([send an email again](https://postilon.com/docs/sending#send-an-email-again)), `CheckAsync(fields)`, `ValidateAsync(email)`, `ValidateBatchAsync(emails)`, `ShareAsync(emailId)`, `ExportCsvAsync(filter)` |
| `Domains` | `CreateAsync(fields)`, `ListAsync(filter)`, `GetAsync(domainId)`, `VerifyAsync(domainId)`, `GetConnectLinkAsync(domainId)`, `GetZoneFileAsync(domainId)`, `GetDmarcReportAsync(domainId, filter)`, `UpdateAsync(domainId, fields)`, `DeleteAsync(domainId)`, `GetTrackingAsync(domainId)`, `SetTrackingAsync(domainId, fields)`, `VerifyTrackingAsync(domainId)`, `DeleteTrackingAsync(domainId)` |
| `Templates` | `CreateAsync(fields)`, `ListAsync(filter)`, `GetAsync(templateId)`, `UpdateAsync(templateId, fields)`, `PublishAsync(templateId)`, `DuplicateAsync(templateId)`, `ListVersionsAsync(templateId, filter)`, `GetVersionAsync(templateId, version)`, `RestoreVersionAsync(templateId, version)`, `DeleteAsync(templateId)` |
| `Files` | `UploadAsync(fields)`, `ListAsync(filter)`, `DeleteAsync(fileId)` |
| `Suppressions` | `ListAsync(filter)`, `CreateAsync(fields)`, `ImportCsvAsync(csv, fields)` and `ExportCsvAsync()` ([a list as CSV](https://postilon.com/docs/suppressions#import-and-export-a-list)), `DeleteAsync(suppressionId)` |
| `Webhooks` | `CreateAsync(fields)`, `ListAsync(filter)`, `GetAsync(webhookId)`, `UpdateAsync(webhookId, fields)`, `DeleteAsync(webhookId)`, `TestAsync(webhookId)`, `ListEventTypesAsync()`, `ListDeliveriesAsync(filter)`, `ReplayDeliveryAsync(deliveryId)`, `ReplayFailedAsync(webhookId)`, `RotateSecretAsync(webhookId, fields)` ([change the signing secret](https://postilon.com/docs/webhooks#change-the-secret)) |
| `Inbound` | `ListAsync(filter)`, `GetAsync(inboundId)`, `AttachmentAsync(inboundId, index)`, `RawAsync(inboundId)`, `ForwardAsync(inboundId, fields, idempotencyKey)` |
| `ForwardingRules` | `CreateAsync(fields)`, `ListAsync()`, `GetAsync(ruleId)`, `UpdateAsync(ruleId, fields)`, `DeleteAsync(ruleId)` |
| `Streams` | `ListAsync()`, `CreateAsync(fields)`, `GetAsync(name)`, `UpdateAsync(name, fields)`, `DeleteAsync(name)` |
| `Inboxes` | `CreateAsync(fields)`, `ListAsync()`, `GetAsync(inboxId)`, `UpdateAsync(inboxId, fields)`, `DeleteAsync(inboxId)`, `SendAsync(inboxId, fields, idempotencyKey)`, `ListThreadsAsync(inboxId, filter)`, `SearchThreadsAsync(inboxId, filter)`, `GetThreadAsync(inboxId, threadId)`, `UpdateThreadAsync(inboxId, threadId, fields)`, `DeleteThreadAsync(inboxId, threadId)`, `ListThreadEmailsAsync(inboxId, threadId)`, `GetThreadEmailAsync(inboxId, threadId, emailId)`, `ReplyAsync(inboxId, threadId, emailId, fields, idempotencyKey)`, `ForwardAsync(inboxId, threadId, emailId, fields, idempotencyKey)`, `CreateDraftAsync(inboxId, fields)`, `ListDraftsAsync(inboxId, filter)`, `GetDraftAsync(inboxId, draftId)`, `UpdateDraftAsync(inboxId, draftId, fields)`, `DeleteDraftAsync(inboxId, draftId)`, `SendDraftAsync(inboxId, draftId, expectedUpdatedAt)`, `AddDraftAttachmentAsync(inboxId, draftId, fields)`, `DeleteDraftAttachmentAsync(inboxId, draftId, attachmentId)`, `AddThreadLabelsAsync(inboxId, threadId, fields)`, `SetThreadLabelsAsync(inboxId, threadId, fields)`, `RemoveThreadLabelAsync(inboxId, threadId, labelId)`, `ListLabelsAsync(inboxId)`, `CreateLabelAsync(inboxId, fields)`, `UpdateLabelAsync(inboxId, labelId, fields)`, `DeleteLabelAsync(inboxId, labelId)` |
| `Contacts` | `CreateAsync(fields)`, `ListAsync(filter)`, `ExportCsvAsync()`, `GetAsync(contact)`, `UpdateAsync(contact, fields)`, `DeleteAsync(contact)`, `ListSegmentsAsync(contact)`, `AddToSegmentAsync(contact, segmentId)`, `RemoveFromSegmentAsync(contact, segmentId)`, `ListTopicsAsync(contact)`, `ListConsentsAsync(contact, filter)`, `UpdateTopicsAsync(contact, fields)`, `ImportCsvAsync(csv, fields)`, `ListImportsAsync()`, `GetImportAsync(importId)` |
| `ContactProperties` | `CreateAsync(fields)`, `ListAsync()`, `GetAsync(propertyId)`, `UpdateAsync(propertyId, fields)`, `DeleteAsync(propertyId)` |
| `Segments` | `CreateAsync(fields)`, `ListAsync()`, `GetAsync(segmentId)`, `PreviewAsync(conditions)`, `UpdateAsync(segmentId, fields)`, `DeleteAsync(segmentId)`, `ListContactsAsync(segmentId, filter)` |
| `Topics` | `CreateAsync(fields)`, `ListAsync()`, `GetAsync(topicId)`, `UpdateAsync(topicId, fields)`, `DeleteAsync(topicId)` |
| `Forms` | `CreateAsync(fields)`, `ListAsync()`, `GetAsync(formId)`, `UpdateAsync(formId, fields)`, `DeleteAsync(formId)`, `ListSubmissionsAsync(formId, filter)` |
| `Broadcasts` | `CreateAsync(fields)`, `ListAsync(filter)`, `GetAsync(broadcastId)`, `UpdateAsync(broadcastId, fields)`, `DeleteAsync(broadcastId)`, `SendAsync(broadcastId, fields)`, `CancelAsync(broadcastId)`, `ChooseWinnerAsync(broadcastId, winner)`, `DuplicateAsync(broadcastId)`, `TestAsync(broadcastId, fields)`, `ListRecipientsAsync(broadcastId, filter)`, `ExportRecipientsCsvAsync(broadcastId)` |
| `Automations` | `CreateAsync(fields)`, `ListAsync(filter)`, `GetAsync(automationId)`, `UpdateAsync(automationId, fields)`, `DeleteAsync(automationId)`, `DuplicateAsync(automationId)`, `ActivateAsync(automationId)`, `PauseAsync(automationId)`, `TestStepAsync(automationId, stepKey, fields)`, `ListRunsAsync(automationId, filter)`, `GetRunAsync(automationId, runId)`, `CancelRunAsync(automationId, runId)`, `RetryRunAsync(automationId, runId)` |
| `Events` | `SendAsync(fields, idempotencyKey)`, `CreateAsync(fields)`, `ListAsync()`, `GetAsync(eventId)`, `UpdateAsync(eventId, fields)`, `DeleteAsync(eventId)` |
| `Analytics` | `GetAsync(filter)` |
| `Marketing` | `UsageAsync()`, `GetSettingsAsync()`, `UpdateSettingsAsync(fields)` |
| `ApiKeys` | `CreateAsync(fields)`, `ListAsync(filter)`, `PauseAsync(apiKeyId)`, `ResumeAsync(apiKeyId)`, `RevokeAsync(apiKeyId)`, `DeleteAsync(apiKeyId)` |
| `Credits` | `GetAsync(filter)`, `ListLedgerAsync(filter)` |
| `Workspaces` | `UsageAsync()`, `ListAuditLogAsync(filter)` |

`fields` and `filter` are the fields and filters of the [API reference](https://postilon.com/docs/api). A `filter`, an `idempotencyKey` and a `batchValidation` can be left out.

Lists return `object` (`"list"`), `data`, `count`, `total` and `has_more`, and take `limit` (100 by default, at most 1000) and `offset`, newest first. A list method shown without `filter` returns everything at once.

```csharp
var offset = 0;
JsonObject page;
do
{
    page = await postilon.Emails.ListAsync(new { status = "bounced", limit = 100, offset });
    foreach (var bounced in page["data"]!.AsArray())
    {
        Console.WriteLine($"{bounced!["id"]} {bounced["to"]}");
    }
    offset += (int)page["count"]!;
} while ((bool)page["has_more"]!);
```

`Emails.ListEventsAsync` goes by cursor instead, oldest first, to copy the events of all emails into a warehouse. Go on from the last cursor on each run ([guide](https://postilon.com/docs/log-tools#a-warehouse)):

```csharp
var after = await LoadCursorAsync(); // null the first time
JsonObject page;
do
{
    page = await postilon.Emails.ListEventsAsync(new { after, limit = 1000 });
    await StoreAsync(page["data"]!.AsArray());
    after = (string?)page["next_cursor"];
    await SaveCursorAsync(after);
} while ((bool)page["has_more"]!);
```

## Development

`dotnet run --project tests` runs the tests, with the .NET SDK alone; `dotnet pack src -c Release` builds the package.

## License

MIT, see [LICENSE](./LICENSE).
