namespace Coengineer.Portal.Core
{
    public class CoreBackgroundJobOptions : ICoreBackgroundJobOptions
    {
        public string Host { get; set; }
        public uint Port { get; set; }
        public string Database { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public bool Pooling { get; }
    }
}
