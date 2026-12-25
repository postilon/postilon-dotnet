using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Addresses that are not sent to, such as after a bounce.</summary>
public sealed class Suppressions : Resource
{
    internal Suppressions(PostilonClient client) : base(client) { }

    /// <summary>Takes <c>q</c> (addresses that contain a text), <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/suppressions", filter, cancellationToken);

    /// <summary><c>email_address</c>, with optional <c>reason</c> (default <c>manual</c>) and <c>stream</c>
    /// (left out: every stream).</summary>
    public Task<JsonObject> CreateAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/suppressions", fields, cancellationToken: cancellationToken);

    /// <summary><c>POST /v1/suppressions/import</c>: adds the addresses of a CSV file, all or nothing. Of its
    /// columns, <c>email</c> is needed, and <c>reason</c> and <c>stream</c> are read; a file with only
    /// addresses, one on each line, needs no header row. Takes <c>reason</c> (default <c>manual</c>) and
    /// <c>stream</c>, for rows that have none. Addresses already on the list stay as they are, and no
    /// <c>suppression.added</c> events are sent.</summary>
    public Task<JsonObject> ImportCsvAsync(byte[] csv, object? fields = null, CancellationToken cancellationToken = default) =>
        UploadCsvAsync("/v1/suppressions/import", "suppressions.csv", csv, fields, cancellationToken);

    /// <summary><c>GET /v1/suppressions/export.csv</c>: every suppression as CSV text, oldest first, with the
    /// columns an import reads.</summary>
    public Task<string> ExportCsvAsync(CancellationToken cancellationToken = default) =>
        TextAsync("/v1/suppressions/export.csv", cancellationToken: cancellationToken);

    /// <summary>Removes a suppression (<c>sup_…</c>), so the address can be sent to again.</summary>
    public Task<JsonObject> DeleteAsync(string suppressionId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/suppressions/{Id(suppressionId)}", cancellationToken: cancellationToken);
}
