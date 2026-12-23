using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Templates with a draft and published versions.</summary>
public sealed class Templates : Resource
{
    internal Templates(PostilonClient client) : base(client) { }

    /// <summary><c>POST /v1/templates</c></summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/templates", fields, cancellationToken: cancellationToken);

    /// <summary>Takes <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/templates", filter, cancellationToken);

    /// <summary><c>GET /v1/templates/{templateId}</c></summary>
    public Task<JsonObject> GetAsync(string templateId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/templates/{Id(templateId)}", cancellationToken: cancellationToken);

    /// <summary>Changes the draft; emails keep using the published version until <c>publish</c>. Fields
    /// left out (or empty) keep their current value; <c>variables</c> replaces the list (<c>[]</c> clears
    /// it).</summary>
    public Task<JsonObject> UpdateAsync(string templateId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/templates/{Id(templateId)}", fields, cancellationToken: cancellationToken);

    /// <summary>Publishes the draft: emails sent from then on use it.</summary>
    public Task<JsonObject> PublishAsync(string templateId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/templates/{Id(templateId)}/publish", cancellationToken: cancellationToken);

    /// <summary>Copies the draft into a new draft template named "&amp;lt;name&amp;gt; (copy)".</summary>
    public Task<JsonObject> DuplicateAsync(string templateId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/templates/{Id(templateId)}/duplicate", cancellationToken: cancellationToken);

    /// <summary>The versions the template was published in, newest first, without their content; the newest
    /// 50 are kept. Takes <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListVersionsAsync(string templateId, object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/templates/{Id(templateId)}/versions", filter, cancellationToken);

    /// <summary><c>GET /v1/templates/{templateId}/versions/{version}</c></summary>
    public Task<JsonObject> GetVersionAsync(string templateId, int version, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/templates/{Id(templateId)}/versions/{version}", cancellationToken: cancellationToken);

    /// <summary>Copies a version into the draft, replacing it; emails use it once the draft is
    /// published.</summary>
    public Task<JsonObject> RestoreVersionAsync(string templateId, int version, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/templates/{Id(templateId)}/versions/{version}/restore", cancellationToken: cancellationToken);

    /// <summary><c>DELETE /v1/templates/{templateId}</c></summary>
    public Task<JsonObject> DeleteAsync(string templateId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/templates/{Id(templateId)}", cancellationToken: cancellationToken);
}
