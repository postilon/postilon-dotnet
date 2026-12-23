using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Rules that forward received email (<see href="https://postilon.com/docs/inbound#forwarding"/>).
/// Changing them needs a live key.</summary>
public sealed class ForwardingRules : Resource
{
    internal ForwardingRules(PostilonClient client) : base(client) { }

    /// <summary><c>recipient</c> (an address on an inbound domain, or <c>*@reply.acme.com</c> for every
    /// address there), <c>forward_to</c> (an address or up to 5), <c>from_contains</c> and
    /// <c>subject_contains</c> (only emails whose sender or subject contains the text) and <c>enabled</c>
    /// (default <c>true</c>).</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/forwarding-rules", fields, cancellationToken: cancellationToken);

    /// <summary>Every rule, in one list.</summary>
    public Task<JsonObject> ListAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/forwarding-rules", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/forwarding-rules/{ruleId}</c></summary>
    public Task<JsonObject> GetAsync(string ruleId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/forwarding-rules/{Id(ruleId)}", cancellationToken: cancellationToken);

    /// <summary>Changes <c>from_contains</c>, <c>subject_contains</c>, <c>forward_to</c> or
    /// <c>enabled</c>.</summary>
    public Task<JsonObject> UpdateAsync(string ruleId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/forwarding-rules/{Id(ruleId)}", fields, cancellationToken: cancellationToken);

    /// <summary><c>DELETE /v1/forwarding-rules/{ruleId}</c></summary>
    public Task<JsonObject> DeleteAsync(string ruleId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/forwarding-rules/{Id(ruleId)}", cancellationToken: cancellationToken);
}
