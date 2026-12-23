using System.Text.Json.Nodes;

namespace Postilon.Resources;

/// <summary>Files to attach to many emails.</summary>
public sealed class UploadedFiles : Resource
{
    internal UploadedFiles(PostilonClient client) : base(client) { }

    /// <summary>Uploads an attachment to reuse in many emails as <c>"file_id": …</c>. <c>content</c> is the
    /// file as a <c>byte[]</c>, or in Base64.</summary>
    public Task<JsonObject> UploadAsync(object fields, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/v1/files", fields, cancellationToken: cancellationToken);

    /// <summary>Takes <c>limit</c> and <c>offset</c>.</summary>
    public Task<JsonObject> ListAsync(object? filter = null, CancellationToken cancellationToken = default) =>
        FetchAsync("/v1/files", filter, cancellationToken);

    /// <summary><c>DELETE /v1/files/{fileId}</c></summary>
    public Task<JsonObject> DeleteAsync(string fileId, CancellationToken cancellationToken = default) =>
        CallAsync("DELETE", $"/v1/files/{Id(fileId)}", cancellationToken: cancellationToken);
}
