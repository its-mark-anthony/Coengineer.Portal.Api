namespace Coengineer.Portal.Core
{
    public interface ICoreBackgroundJobOptions
    {
        string Host { get; set; }

        uint Port { get; set; }

        string Database { get; set; }

        string User { get; set; }

        string Password { get; set; }

        bool Pooling { get; }
    }
}
