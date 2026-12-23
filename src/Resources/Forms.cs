using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Signup forms that add people to the Audience
/// (<see href="https://postilon.com/docs/forms"/>).</summary>
public sealed class Forms : Resource
{
    internal Forms(PostilonClient client) : base(client) { }

    /// <summary><c>name</c>, and for example <c>title</c>, <c>fields</c> (each with <c>key</c>,
    /// <c>label</c> and <c>required</c>), <c>segment_ids</c>, <c>topic_ids</c>, and <c>confirmation</c>
    /// with the <c>from</c> of the double opt-in email, which is on unless <c>double_opt_in</c> is
    /// <c>false</c>.</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/forms", fields, cancellationToken: cancellationToken);

    /// <summary>Every form, in one list.</summary>
    public Task<JsonObject> ListAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/forms", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/forms/{formId}</c></summary>
    public Task<JsonObject> GetAsync(string formId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/forms/{Id(formId)}", cancellationToken: cancellationToken);

    /// <summary><c>PATCH /v1/forms/{formId}</c></summary>
    public Task<JsonObject> UpdateAsync(string formId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/forms/{Id(formId)}", fields, cancellationToken: cancellationToken);

    /// <summary>Deletes the form and its signups; the contacts stay.</summary>
    public Task<JsonObject> DeleteAsync(string formId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/forms/{Id(formId)}", cancellationToken: cancellationToken);

    /// <summary>Who signed up, newest first: one entry per email address. Takes <c>status</c>
    /// (<c>pending</c> or <c>confirmed</c>), <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListSubmissionsAsync(string formId, object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/forms/{Id(formId)}/submissions", filter, cancellationToken);
}
