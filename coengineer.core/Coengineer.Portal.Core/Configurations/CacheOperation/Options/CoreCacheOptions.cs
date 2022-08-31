namespace Coengineer.Portal.Core
{
    public class CoreCacheOptions : ICoreCacheOptions
    {
        public string Host { get; set; }
        public uint Port { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public uint MaxStoreTimeInHour { get; set; } = 24;
    }
}
