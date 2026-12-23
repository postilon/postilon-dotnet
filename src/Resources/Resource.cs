using System.Text;
using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>What the resources share.</summary>
public abstract class Resource
{
    private protected readonly PostilonClient Client;

    private protected Resource(PostilonClient client) => Client = client;

    private protected Task<JsonObject> FetchAsync(string path, object? filter = null, CancellationToken cancellationToken = default) =>
        Client.FetchAsync(path, filter, cancellationToken);

    private protected Task<byte[]> DownloadAsync(string path, object? filter = null, CancellationToken cancellationToken = default) =>
        Client.DownloadAsync(path, filter, cancellationToken);

    private protected async Task<string> TextAsync(string path, object? filter = null, CancellationToken cancellationToken = default) =>
        Encoding.UTF8.GetString(await Client.DownloadAsync(path, filter, cancellationToken).ConfigureAwait(false));

    private protected Task<JsonObject> CallAsync(
        string verb, string path, object? body = null, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        Client.JsonAsync(new HttpMethod(verb), path, body, [new("Idempotency-Key", idempotencyKey)], cancellationToken);

    /// <summary>An ID, name or address as one segment of a path. Without one, the path would name the whole collection.</summary>
    private protected static string Id(string value) =>
        string.IsNullOrEmpty(value) ? throw new ArgumentException("An ID is required", nameof(value)) : Uri.EscapeDataString(value);
}
