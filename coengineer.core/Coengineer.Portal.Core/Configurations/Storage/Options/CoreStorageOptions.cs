namespace Coengineer.Portal.Core
{
    public class CoreStorageOptions : ICoreStorageOptions
    {
        public string AccessName { get; set; }
        public string AccessKey { get; set; }
        public string EndpointSuffix { get; set; }
    }
}
