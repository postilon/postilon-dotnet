using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>The workspace's credits. Credits are bought in the dashboard.</summary>
public sealed class Credits : Resource
{
    internal Credits(PostilonClient client) : base(client) { }

    /// <summary><c>GET /v1/credits</c>: <c>plan</c> (its <c>id</c>, <c>emails</c>, <c>used</c>,
    /// <c>resets_at</c>), <c>credit_balance</c>, <c>next_expiry</c> (<c>at</c> and <c>credits</c>, or
    /// null), <c>live_sent_24h</c> (live recipients in the last 24 hours) and <c>monthly_usage</c>. Takes
    /// <c>tz</c> (an IANA time zone for the months).</summary>
    public Task<JsonObject> GetAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/credits", filter, cancellationToken);

    /// <summary><c>GET /v1/credits/ledger</c>: every change of the balance, newest first. Takes
    /// <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListLedgerAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/credits/ledger", filter, cancellationToken);
}
