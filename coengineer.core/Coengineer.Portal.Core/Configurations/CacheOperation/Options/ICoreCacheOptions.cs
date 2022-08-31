namespace Coengineer.Portal.Core
{
    public interface ICoreCacheOptions
    {
        string Host { get; }

        uint Port { get; }

        string User { get; }

        string Password { get; }

        uint MaxStoreTimeInHour { get; }
    }
}
