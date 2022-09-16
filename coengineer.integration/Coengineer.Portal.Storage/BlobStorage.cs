using System;
using System.IO;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Storage
{
    public class BlobStorage : IBlobStorage
    {
        private readonly ILogger<BlobStorage> _logger;
        private readonly IStorageConfig _config;
        private readonly BlobServiceClient _blobServiceClient;

        public BlobStorage(
            IStorageConfig config,
            ILogger<BlobStorage> logger)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _blobServiceClient = new BlobServiceClient(_config.ConnectionString);
        }

        public async Task<byte[]> GetContentAsync(BlobStorageFile file)
        {
            try
            {
                var container = await GetBlobContainerClientAsync(file);
                var blobContent = container.GetBlobClient(file.Name);

                using var contentStream = await blobContent.OpenReadAsync();
                using var reader = new MemoryStream();
                await contentStream.CopyToAsync(reader);
                return reader.ToArray();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting content {file.Name}: {ex.Message}");
                return null;
            }
        }

        public async Task<Stream> GetStreamAsync(BlobStorageFile file)
        {
            try
            {
                var container = await GetBlobContainerClientAsync(file);
                var blobContent = container.GetBlobClient(file.Name);

                using var contentStream = await blobContent.OpenReadAsync();
                using var reader = new MemoryStream();
                await contentStream.CopyToAsync(reader);
                return reader;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting content {file.Name}: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> IsExistAsync(BlobStorageFile file)
        {
            try
            {
                var container = await GetBlobContainerClientAsync(file);
                var blobContent = container.GetBlobClient(file.Name);
                return await blobContent.ExistsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error checking content {file.Name}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteAsync(BlobStorageFile file)
        {
            try
            {
                var container = await GetBlobContainerClientAsync(file);
                var blobContent = container.GetBlobClient(file.Name);
                return await blobContent.DeleteIfExistsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting {file.Name}: {ex.Message}");
                return false;
            }
        }

        public async Task<StorageFileInfo> UploadAsync(BlobStorageFile file, Stream stream)
        {
            try
            {
                var container = await GetBlobContainerClientAsync(file);
                var blobContent = container.GetBlobClient(file.Name);
                var contentInfo = await blobContent.UploadAsync(stream);

                return new StorageFileInfo()
                {
                    FileUrl = GetCdnAbsoluteUri(file),
                    Succeeded = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error uploading {file.Name}: {ex.Message}");
                return new StorageFileInfo()
                {
                    FileUrl = null,
                    Succeeded = false
                };
            }
        }

        public async Task<StorageFileInfo> UploadAsync(BlobStorageFile file, byte[] content)
        {
            try
            {
                var container = await GetBlobContainerClientAsync(file);
                var blobContent = container.GetBlobClient(file.Name);

                using var writer = new MemoryStream(content);
                var contentInfo = await blobContent.UploadAsync(writer);

                return new StorageFileInfo()
                {
                    FileUrl = GetCdnAbsoluteUri(file),
                    Succeeded = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error uploading {file.Name}: {ex.Message}");
                return new StorageFileInfo()
                {
                    FileUrl = null,
                    Succeeded = false
                };
            }
        }

        public async Task<bool> DownloadAsync(BlobStorageFile file, Stream stream)
        {
            try
            {
                var container = await GetBlobContainerClientAsync(file);
                var blobContent = container.GetBlobClient(file.Name);
                await blobContent.DownloadToAsync(stream);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error downloading {file.Name}: {ex.Message}");
                return false;
            }
        }

        private async Task<BlobContainerClient> GetBlobContainerClientAsync(BlobStorageFile file)
        {
            try
            {
                var container = _blobServiceClient
                    .GetBlobContainerClient(file.Container);

                await container.CreateIfNotExistsAsync();

                return container;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Cannot find blob container name: {ex.Message}");
                throw;
            }
        }

        private string GetCdnAbsoluteUri(BlobStorageFile file)
        {
            return $"{_config.CdnHost}/{file.Endpoint}";
        }
    }
}
