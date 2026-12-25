using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>The marketing plan's usage, and the settings broadcasts share.</summary>
public sealed class Marketing : Resource
{
    internal Marketing(PostilonClient client) : base(client) { }

    /// <summary>Contacts, segments and broadcast emails this month against the plan,
    /// <c>automation_runs_this_month</c>, <c>card_saved</c> and <c>available</c>.</summary>
    public Task<JsonObject> UsageAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/marketing/usage", cancellationToken: cancellationToken);

    /// <summary>The postal address broadcasts show (<c>postal_address</c>), and the most marketing emails a
    /// contact gets (<c>contact_limit</c>, null for no limit).</summary>
    public Task<JsonObject> GetSettingsAsync(CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/marketing/settings", cancellationToken: cancellationToken);

    /// <summary><c>"postal_address": …, "contact_limit": {"emails": 3, "days": 7}</c>; one left out stays as
    /// it is.</summary>
    public Task<JsonObject> UpdateSettingsAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("PUT", "/v1/marketing/settings", fields, cancellationToken: cancellationToken);
}
