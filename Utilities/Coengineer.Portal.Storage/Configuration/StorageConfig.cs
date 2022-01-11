namespace Coengineer.Portal.Storage
{
    public class StorageConfig : IStorageConfig
    {
        public string AccessName { get; set; }

        public string AccessKey { get; set; }

        public string EndpointSuffix { get; set; }

        public string CdnHost { get; set; }

        public string ConnectionString
        {
            get
            {
                return $"DefaultEndpointsProtocol=https;" +
                    $"AccountName={AccessName};" +
                    $"AccountKey={AccessKey};" +
                    $"EndpointSuffix={EndpointSuffix};";
            }
        }
    }
}
