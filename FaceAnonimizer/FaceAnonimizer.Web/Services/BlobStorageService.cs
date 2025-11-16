using Azure.Storage.Blobs;
using Azure.Storage.Sas;

namespace FaceAnonimizer.Web.Services;

public interface IBlobStorageWriterService
{
    Task UploadFileAsync(IFormFile file, string id);
}

public class BlobStorageWriterService(string connectionString, string containerName) : IBlobStorageWriterService
{
    private readonly BlobContainerClient _blobContainerClient = new BlobServiceClient(connectionString)
        .GetBlobContainerClient(containerName);

    public async Task UploadFileAsync(IFormFile file, string id)
    {
        var blobClient = _blobContainerClient.GetBlobClient(id);

        await using var stream = file.OpenReadStream();

        await blobClient.UploadAsync(stream, true);
    }
}

public interface IBlobStorageReaderService
{
    Task<Stream> DownloadFileAsync(string blobName);
    string GetBlobSasUrl(string fileId);
}

public class BlobStorageReaderService(string connectionString, string containerName) : IBlobStorageReaderService
{
    private readonly BlobContainerClient _blobContainerClient = new BlobServiceClient(connectionString).GetBlobContainerClient(containerName);

    public async Task<Stream> DownloadFileAsync(string blobName)
    {
        var blobClient = _blobContainerClient.GetBlobClient(blobName);

        if (await blobClient.ExistsAsync())
            return await blobClient.OpenReadAsync();

        throw new FileNotFoundException("Blob not found in storage.");
    }

    public string GetBlobSasUrl(string blobName)
    {
        var blobClient = _blobContainerClient.GetBlobClient(blobName);

        if (!blobClient.CanGenerateSasUri)
            throw new InvalidOperationException(
                "Blob client cannot generate SAS URI. Make sure the storage account key is used.");

        var sasBuilder = new BlobSasBuilder
        {
            BlobContainerName = _blobContainerClient.Name,
            BlobName = blobName,
            Resource = "b",
            ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(30)
        };
        sasBuilder.SetPermissions(BlobSasPermissions.Read);

        var sasUri = blobClient.GenerateSasUri(sasBuilder);
        return sasUri.ToString();
    }
}