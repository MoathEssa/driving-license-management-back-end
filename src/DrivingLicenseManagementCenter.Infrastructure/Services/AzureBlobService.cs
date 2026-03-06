using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using DrivingLicenseManagementCenter.Application.Abstractions.Services;
using Microsoft.Extensions.Configuration;

namespace DrivingLicenseManagementCenter.Infrastructure.Services;

public class AzureBlobService : IAzureBlobService
{
    private readonly BlobContainerClient _container;

    public AzureBlobService(IConfiguration configuration)
    {
        var connectionString = configuration["AzureStorage:ConnectionString"]
            ?? throw new InvalidOperationException("AzureStorage:ConnectionString is not configured.");
        var containerName = configuration["AzureStorage:ContainerName"]
            ?? throw new InvalidOperationException("AzureStorage:ContainerName is not configured.");

        _container = new BlobContainerClient(connectionString, containerName);
    }

    public async Task<string> UploadAsync(
        Stream content,
        string blobName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        // Ensure the container exists (idempotent)
        await _container.CreateIfNotExistsAsync(PublicAccessType.None, cancellationToken: cancellationToken);

        var blob = _container.GetBlobClient(blobName);

        await blob.UploadAsync(content, new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
        }, cancellationToken);

        return blob.Uri.ToString();
    }

    public async Task DeleteAsync(string blobUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(blobUrl))
            return;

        // Extract blob name from the full URL
        // URL format: https://<account>.blob.core.windows.net/<container>/<blobName>
        var uri = new Uri(blobUrl);
        // uri.AbsolutePath = "/<container>/<blobName>"
        var path = uri.AbsolutePath.TrimStart('/');
        var containerPrefix = _container.Name + "/";
        if (!path.StartsWith(containerPrefix, StringComparison.OrdinalIgnoreCase))
            return; // Not our container — ignore

        var blobName = path[containerPrefix.Length..];
        var blob = _container.GetBlobClient(blobName);
        await blob.DeleteIfExistsAsync(cancellationToken: cancellationToken);
    }
}
