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

        public async Task<byte[]> GetContentAsync(string name)
        {
            try
            {
                var container = await GetBlobContainerClientAsync();
                var blobContent = container.GetBlobClient(name);

                using var contentStream = await blobContent.OpenReadAsync();
                using var reader = new MemoryStream();
                await contentStream.CopyToAsync(reader);
                return reader.ToArray();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting {name}: {ex.Message}");
                return null;
            }
        }

        public async Task<Stream> GetStreamAsync(string name)
        {
            try
            {
                var container = await GetBlobContainerClientAsync();
                var blobContent = container.GetBlobClient(name);

                using var contentStream = await blobContent.OpenReadAsync();
                using var reader = new MemoryStream();
                await contentStream.CopyToAsync(reader);
                return reader;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting {name}: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> IsExistAsync(string name)
        {
            try
            {
                var container = await GetBlobContainerClientAsync();
                var blobContent = container.GetBlobClient(name);
                return await blobContent.ExistsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting {name}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteAsync(string name)
        {
            try
            {
                var container = await GetBlobContainerClientAsync();
                var blobContent = container.GetBlobClient(name);
                return await blobContent.DeleteIfExistsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting {name}: {ex.Message}");
                return false;
            }
        }

        public async Task<StorageFileInfo> UploadAsync(string name, Stream stream)
        {
            try
            {
                var container = await GetBlobContainerClientAsync();
                var blobContent = container.GetBlobClient(name);
                var contentInfo = await blobContent.UploadAsync(stream);

                return new StorageFileInfo()
                {
                    FileUrl = blobContent.Uri.AbsoluteUri,
                    Succeeded = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error uploading {name}: {ex.Message}");
                return new StorageFileInfo()
                {
                    FileUrl = null,
                    Succeeded = false
                };
            }
        }

        public async Task<StorageFileInfo> UploadAsync(string name, byte[] content)
        {
            try
            {
                var container = await GetBlobContainerClientAsync();
                var blobContent = container.GetBlobClient(name);

                using var writer = new MemoryStream(content);
                var contentInfo = await blobContent.UploadAsync(writer);

                return new StorageFileInfo()
                {
                    FileUrl = blobContent.Uri.AbsoluteUri,
                    Succeeded = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error uploading {name}: {ex.Message}");
                return new StorageFileInfo()
                {
                    FileUrl = null,
                    Succeeded = false
                };
            }
        }

        public async Task<bool> DownloadAsync(string name, Stream stream)
        {
            try
            {
                var container = await GetBlobContainerClientAsync();
                var blobContent = container.GetBlobClient(name);
                await blobContent.DownloadToAsync(stream);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error downloading {name}: {ex.Message}");
                return false;
            }
        }

        private async Task<BlobContainerClient> GetBlobContainerClientAsync()
        {
            try
            {
                // TODO(apascual): Change the container name and set to configuration
                var container = _blobServiceClient
                    .GetBlobContainerClient("test-images");

                await container.CreateIfNotExistsAsync();
                return container;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Cannot find blob container name: {ex.Message}");
                throw;
            }
        }
    }
}
