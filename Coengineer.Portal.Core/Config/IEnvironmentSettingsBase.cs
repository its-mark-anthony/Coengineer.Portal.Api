namespace Coengineer.Portal.Core
{
    public interface IEnvironmentSettingsBase
    {
        #region Database
        string DbHost { get; }

        string DbPort { get; }

        string DbName { get; }

        string DbUser { get; }

        string DbPassword { get; }

        string DbPooling { get; }
        #endregion

        #region RabbitMq
        string RabbitMqHost { get; }

        string RabbitMqUser { get; }

        string RabbitMqPassword { get; }

        string RabbitMqRetryCount { get; }

        string RabbitMqExchange { get; }

        string RabbitMqQueueName { get; }
        #endregion

        #region Authentication
        string JwtPublicKey { get; }

        string JwtValidAudience { get; }

        string JwtValidIssuer { get; }

        string JwtCookieName { get; }
        #endregion

        void LogSettings();
    }
}
