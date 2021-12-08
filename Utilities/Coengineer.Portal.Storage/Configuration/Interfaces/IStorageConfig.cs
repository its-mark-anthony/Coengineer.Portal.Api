namespace Coengineer.Portal.Storage
{
    public interface IStorageConfig
    {
        string AccessName { get; set; }

        string AccessKey { get; set;  }

        string EndpointSuffix { get; set; }

        string CdnHost { get; set; }

        string ConnectionString { get; }
    }
}
