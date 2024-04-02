using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Storage
{
    public class BlobStorageFile
    {
        public string Name { get; set; }
        public AttachmentEntityType EntityType { get; set; }

        public string Endpoint => $"{Container}/{Name}";

        public string Container => EntityType
            .ToContainerFormattedString()
            .ToSnakeCase()
            .Trim();
    }
}
