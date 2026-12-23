using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>The workspace's sending numbers.</summary>
public sealed class Analytics : Resource
{
    internal Analytics(PostilonClient client) : base(client) { }

    /// <summary><c>GET /v1/analytics</c>: the workspace's emails per day, with <c>series</c>,
    /// <c>totals</c>, <c>rates</c>, <c>domains</c>, <c>providers</c> (per mailbox provider), <c>tags</c>,
    /// <c>templates</c>, <c>links</c> (clicks per link) and <c>bounces</c>. Takes <c>days</c> (default 30,
    /// at most 366) or <c>from</c> and <c>to</c> (<c>YYYY-MM-DD</c>), <c>tz</c> (an IANA time zone), and
    /// the filters <c>status</c>, <c>source</c>, <c>stream</c>, <c>domain</c>, <c>tag</c>
    /// (<c>name:value</c>, or a name) and <c>template_id</c>.</summary>
    public Task<JsonObject> GetAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/analytics", filter, cancellationToken);
}
