using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Emails sent on their own when an event, segment or property change starts a run
/// (<see href="https://postilon.com/docs/automations"/>).</summary>
public sealed class Automations : Resource
{
    internal Automations(PostilonClient client) : base(client) { }

    /// <summary>Creates a draft: <c>name</c>, <c>trigger</c> and <c>steps</c>; with <c>status</c>
    /// <c>active</c>, it is activated too.</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/automations", fields, cancellationToken: cancellationToken);

    /// <summary>Newest first, without step content. Takes <c>status</c>, <c>limit</c> and
    /// <c>offset</c>.</summary>
    public Task<JsonObject> ListAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/automations", filter, cancellationToken);

    /// <summary>With <c>stats</c> of its runs and emails.</summary>
    public Task<JsonObject> GetAsync(string automationId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/automations/{Id(automationId)}", cancellationToken: cancellationToken);

    /// <summary>Changes a draft or paused automation; of an active one, only <c>name</c>.</summary>
    public Task<JsonObject> UpdateAsync(string automationId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/automations/{Id(automationId)}", fields, cancellationToken: cancellationToken);

    /// <summary>Deletes the automation and its runs.</summary>
    public Task<JsonObject> DeleteAsync(string automationId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/automations/{Id(automationId)}", cancellationToken: cancellationToken);

    /// <summary>Copies the automation, without its runs, into a new draft named "&amp;lt;name&amp;gt;
    /// (copy)".</summary>
    public Task<JsonObject> DuplicateAsync(string automationId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/automations/{Id(automationId)}/duplicate", cancellationToken: cancellationToken);

    /// <summary>Checks the automation and turns it on.</summary>
    public Task<JsonObject> ActivateAsync(string automationId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/automations/{Id(automationId)}/activate", cancellationToken: cancellationToken);

    /// <summary>Stops new runs; runs in progress wait.</summary>
    public Task<JsonObject> PauseAsync(string automationId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/automations/{Id(automationId)}/pause", cancellationToken: cancellationToken);

    /// <summary>Sends a <c>send_email</c> step, in any branch, as a test to up to 5 addresses: <c>"to":
    /// ["you@acme.com"], "payload": { "plan": "free" }</c>, <c>payload</c> filling <c>{{ event.*
    /// }}</c>.</summary>
    public Task<JsonObject> TestStepAsync(string automationId, string stepKey, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/automations/{Id(automationId)}/steps/{Id(stepKey)}/test", fields, cancellationToken: cancellationToken);

    /// <summary>The automation's runs, newest first. Takes <c>status</c> (comma-separated, such as
    /// <c>running,failed</c>), <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListRunsAsync(string automationId, object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/automations/{Id(automationId)}/runs", filter, cancellationToken);

    /// <summary>One run, with the steps it went through.</summary>
    public Task<JsonObject> GetRunAsync(string automationId, string runId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/automations/{Id(automationId)}/runs/{Id(runId)}", cancellationToken: cancellationToken);

    /// <summary>Cancels a running or <c>quota_exceeded</c> run.</summary>
    public Task<JsonObject> CancelRunAsync(string automationId, string runId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/automations/{Id(automationId)}/runs/{Id(runId)}/cancel", cancellationToken: cancellationToken);

    /// <summary>Retries a run without sending the event again; the automation must be active. A
    /// <c>failed</c> run is retried once, within 30 days, if it sent no email, as a new run from the
    /// trigger (<c>retry_of</c>); a <c>quota_exceeded</c> run goes on at once (402 <c>card_required</c>, or
    /// 429 <c>marketing_limit_reached</c> while what held it is there). Returns the run that goes on. It
    /// can send real email.</summary>
    public Task<JsonObject> RetryRunAsync(string automationId, string runId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/automations/{Id(automationId)}/runs/{Id(runId)}/retry", cancellationToken: cancellationToken);
}
