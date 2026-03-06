namespace DrivingLicenseManagementCenter.Application.Abstractions.Services;

/// <summary>
/// Abstraction for Azure Blob Storage operations.
/// Keeps Application layer free of Azure SDK dependencies.
/// </summary>
public interface IAzureBlobService
{
    /// <summary>
    /// Upload a stream to blob storage in the configured container.
    /// Returns the full public URL of the uploaded blob.
    /// </summary>
    Task<string> UploadAsync(
        Stream content,
        string blobName,
        string contentType,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete a blob by its full URL.
    /// Silently succeeds if the blob does not exist.
    /// </summary>
    Task DeleteAsync(string blobUrl, CancellationToken cancellationToken = default);
}
