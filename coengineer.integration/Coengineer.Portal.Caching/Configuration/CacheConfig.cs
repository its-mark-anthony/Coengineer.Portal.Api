namespace Coengineer.Portal.Caching
{
    public class CacheConfig : ICacheConfig
    {
        public required string Host { get; set; }

        public uint Port { get; set; }

        public required string User { get; set; }

        public required string Password { get; set; }

        public uint MaxStoreTimeInHour { get; set; }
    }
}
