using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>The people broadcasts go to (<see href="https://postilon.com/docs/audience"/>). A contact is
/// named by its ID or its email address.</summary>
public sealed class Contacts : Resource
{
    internal Contacts(PostilonClient client) : base(client) { }

    /// <summary><c>email</c>, with optional <c>first_name</c>, <c>last_name</c>, <c>language</c>,
    /// <c>unsubscribed</c>, <c>properties</c>, <c>segments</c> (<c>[{ "id": "seg_…" }]</c>) and
    /// <c>topics</c> (<c>[{ "id": "top_…", "subscription": "opt_in" }]</c>).</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/contacts", fields, cancellationToken: cancellationToken);

    /// <summary>Newest first; <c>q</c> searches the address and names, <c>segment_id</c> keeps one
    /// segment's contacts. Takes <c>q</c>, <c>segment_id</c>, <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/contacts", filter, cancellationToken);

    /// <summary><c>GET /v1/contacts/export.csv</c>: every contact as CSV text, oldest first, with one
    /// column per property.</summary>
    public Task<string> ExportCsvAsync(CancellationToken cancellationToken = default) =>
        TextAsync("/v1/contacts/export.csv", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/contacts/{contact}</c></summary>
    public Task<JsonObject> GetAsync(string contact, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/contacts/{Id(contact)}", cancellationToken: cancellationToken);

    /// <summary>Changes only the fields given; <c>properties</c> are merged, and a <c>null</c> value
    /// removes one.</summary>
    public Task<JsonObject> UpdateAsync(string contact, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/contacts/{Id(contact)}", fields, cancellationToken: cancellationToken);

    /// <summary><c>DELETE /v1/contacts/{contact}</c></summary>
    public Task<JsonObject> DeleteAsync(string contact, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/contacts/{Id(contact)}", cancellationToken: cancellationToken);

    /// <summary>The contact's segments.</summary>
    public Task<JsonObject> ListSegmentsAsync(string contact, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/contacts/{Id(contact)}/segments", cancellationToken: cancellationToken);

    /// <summary><c>POST /v1/contacts/{contact}/segments/{segmentId}</c></summary>
    public Task<JsonObject> AddToSegmentAsync(string contact, string segmentId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/contacts/{Id(contact)}/segments/{Id(segmentId)}", cancellationToken: cancellationToken);

    /// <summary><c>DELETE /v1/contacts/{contact}/segments/{segmentId}</c></summary>
    public Task<JsonObject> RemoveFromSegmentAsync(string contact, string segmentId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/contacts/{Id(contact)}/segments/{Id(segmentId)}", cancellationToken: cancellationToken);

    /// <summary>The contact's subscription to every topic.</summary>
    public Task<JsonObject> ListTopicsAsync(string contact, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/contacts/{Id(contact)}/topics", cancellationToken: cancellationToken);

    /// <summary>As <c>#listConsents(String)</c>, with <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListConsentsAsync(string contact, object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/contacts/{Id(contact)}/consents", filter, cancellationToken);

    /// <summary><c>"topics": [{ "id": "top_…", "subscription": "opt_in" or "opt_out" }]</c>.</summary>
    public Task<JsonObject> UpdateTopicsAsync(string contact, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/contacts/{Id(contact)}/topics", fields, cancellationToken: cancellationToken);

    /// <summary><c>POST /v1/contacts/imports</c>: imports a CSV file with a header row, all or nothing. Takes
    /// <c>column_map</c>, <c>on_conflict</c> (<c>upsert</c> or <c>skip</c>), <c>segments</c> and
    /// <c>topics</c>, such as <c>new { segments = new[] { new { id = "seg_…" } } }</c>.</summary>
    public Task<JsonObject> ImportCsvAsync(byte[] csv, object? fields = null, CancellationToken cancellationToken = default)
    {
        var form = new MultipartFormDataContent();
        foreach (var (name, value) in JsonNode.Parse(PostilonClient.ToJson(fields ?? new { }))!.AsObject())
        {
            if (value is not null) // text as it is, the rest as JSON
            {
                form.Add(new StringContent(value.ToString()), name);
            }
        }
        form.Add(new ByteArrayContent(csv), "file", "contacts.csv");
        return CallAsync("POST", "/v1/contacts/imports", form, cancellationToken: cancellationToken);
    }

    /// <summary>Recent imports.</summary>
    public Task<JsonObject> ListImportsAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/contacts/imports", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/contacts/imports/{importId}</c></summary>
    public Task<JsonObject> GetImportAsync(string importId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/contacts/imports/{Id(importId)}", cancellationToken: cancellationToken);
}
