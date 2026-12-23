using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>The domains email is sent from.</summary>
public sealed class Domains : Resource
{
    internal Domains(PostilonClient client) : base(client) { }

    /// <summary><c>POST /v1/domains</c></summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/domains", fields, cancellationToken: cancellationToken);

    /// <summary>Takes <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/domains", filter, cancellationToken);

    /// <summary><c>GET /v1/domains/{domainId}</c></summary>
    public Task<JsonObject> GetAsync(string domainId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/domains/{Id(domainId)}", cancellationToken: cancellationToken);

    /// <summary>Checks the domain's DNS records now.</summary>
    public Task<JsonObject> VerifyAsync(string domainId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/domains/{Id(domainId)}/verify", cancellationToken: cancellationToken);

    /// <summary><c>links</c> at which the owner of the domain approves adding its missing DNS records, when
    /// its DNS is at Cloudflare; <c>supported</c> is false otherwise.</summary>
    public Task<JsonObject> GetConnectLinkAsync(string domainId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/domains/{Id(domainId)}/connect-link", cancellationToken: cancellationToken);

    /// <summary>The records DNS does not have yet as a zone file (BIND's format), to import at a DNS
    /// provider.</summary>
    public Task<string> GetZoneFileAsync(string domainId, CancellationToken cancellationToken = default) =>
        TextAsync($"/v1/domains/{Id(domainId)}/zone-file", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/domains/{id}/dmarc</c>: what mail providers reported about the mail sent in the
    /// domain's name, by sender, and its DMARC record. Takes <c>days</c>: 7, 30 (the default) or
    /// 90.</summary>
    public Task<JsonObject> GetDmarcReportAsync(string domainId, object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/domains/{Id(domainId)}/dmarc", filter, cancellationToken);

    /// <summary>Turns open or click tracking on or off, or inbound email (<c>inbound_domain</c>, <c>""</c>
    /// for off).</summary>
    public Task<JsonObject> UpdateAsync(string domainId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PATCH", $"/v1/domains/{Id(domainId)}", fields, cancellationToken: cancellationToken);

    /// <summary><c>DELETE /v1/domains/{domainId}</c></summary>
    public Task<JsonObject> DeleteAsync(string domainId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/domains/{Id(domainId)}", cancellationToken: cancellationToken);

    /// <summary><c>GET /v1/domains/{id}/tracking</c>: the custom tracking subdomain, with <c>hostname</c>,
    /// <c>status</c> (<c>pending</c>, <c>active</c> or <c>failed</c>), <c>record</c> (the CNAME to add) and
    /// <c>error</c>.</summary>
    public Task<JsonObject> GetTrackingAsync(string domainId, CancellationToken cancellationToken = default) =>
        FetchAsync($"/v1/domains/{Id(domainId)}/tracking", cancellationToken: cancellationToken);

    /// <summary><c>PUT /v1/domains/{id}/tracking</c>: sets the tracking subdomain, such as <c>"subdomain":
    /// "links"</c>.</summary>
    public Task<JsonObject> SetTrackingAsync(string domainId, object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PUT", $"/v1/domains/{Id(domainId)}/tracking", fields, cancellationToken: cancellationToken);

    /// <summary>Checks the tracking subdomain's CNAME again now.</summary>
    public Task<JsonObject> VerifyTrackingAsync(string domainId, CancellationToken cancellationToken = default) =>
        CallAsync("POST", $"/v1/domains/{Id(domainId)}/tracking/verify", cancellationToken: cancellationToken);

    /// <summary><c>DELETE /v1/domains/{domainId}/tracking</c></summary>
    public Task<JsonObject> DeleteTrackingAsync(string domainId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/domains/{Id(domainId)}/tracking", cancellationToken: cancellationToken);
}
