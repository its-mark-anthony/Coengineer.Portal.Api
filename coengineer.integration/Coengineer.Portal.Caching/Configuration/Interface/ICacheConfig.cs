namespace Coengineer.Portal.Caching
{
    public interface ICacheConfig
    {
        string Host { get; }

        uint Port { get; }

        string User { get; }

        string Password { get; }

        uint MaxStoreTimeInHour { get; }
    }
}
