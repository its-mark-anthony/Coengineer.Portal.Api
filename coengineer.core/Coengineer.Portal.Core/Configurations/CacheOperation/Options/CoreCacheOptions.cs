namespace Coengineer.Portal.Core
{
    public class CoreCacheOptions : ICoreCacheOptions
    {
        public required string Host { get; set; }
        public uint Port { get; set; }
        public required string User { get; set; }
        public required string Password { get; set; }
        public uint MaxStoreTimeInHour { get; set; } = 24;
    }
}
