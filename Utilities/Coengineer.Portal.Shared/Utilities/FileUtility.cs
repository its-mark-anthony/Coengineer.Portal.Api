using Microsoft.AspNetCore.StaticFiles;

namespace Coengineer.Portal.Shared
{
    public static class FileUtility
    {
        /// <summary>
        /// Gets mime type from the given file path
        /// </summary>
        /// <param name="filePath">File path where to extract the mimetype</param>
        public static string GetMimeType(string filePath)
        {
            const string DefaultContentType = "application/octet-stream";

            var provider = new FileExtensionContentTypeProvider();

            if (!provider.TryGetContentType(filePath, out string contentType))
            {
                contentType = DefaultContentType;
            }
            return contentType;
        }
    }
}
