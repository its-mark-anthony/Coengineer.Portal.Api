using System.IO;
using System.Threading.Tasks;

namespace Coengineer.Portal.Storage
{
    public interface IBlobStorage
    {
        Task<byte[]> GetContentAsync(BlobStorageFile file);
        Task<Stream> GetStreamAsync(BlobStorageFile file);

        Task<bool> IsExistAsync(BlobStorageFile file);
        Task<bool> DeleteAsync(BlobStorageFile file);

        Task<StorageFileInfo> UploadAsync(BlobStorageFile file, Stream stream);
        Task<StorageFileInfo> UploadAsync(BlobStorageFile file, byte[] content);
        Task<bool> DownloadAsync(BlobStorageFile file, Stream stream);

        // TODO(apascual):
        // 1. Need to check on how to set the endpoint, is it per settings per company?
        // 2. Should we have a settings per company? we need to prepare for that :)
    }
}
 