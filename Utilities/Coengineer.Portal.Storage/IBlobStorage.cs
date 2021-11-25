using System.IO;
using System.Threading.Tasks;

namespace Coengineer.Portal.Storage
{
    public interface IBlobStorage
    {
        Task<byte[]> GetContentAsync(string name);
        Task<Stream> GetStreamAsync(string name);

        Task<bool> IsExistAsync(string name);
        Task<bool> DeleteAsync(string name);

        Task<StorageFileInfo> UploadAsync(string name, Stream stream);
        Task<StorageFileInfo> UploadAsync(string name, byte[] content);
        Task<bool> DownloadAsync(string name, Stream stream);

        // TODO(apascual):
        // 1. Need to check on how to set the endpoint, is it per settings per company?
        // 2. Should we have a settings per company? we need to prepare for that :)
    }
}
 