namespace Coengineer.Portal.Core
{
    public interface ICoreStorageOptions
    {
        string AccessName { get; set; }

        string AccessKey { get; set; }

        string EndpointSuffix { get; set; }

        string CdnHost { get; set; }
    }
}
