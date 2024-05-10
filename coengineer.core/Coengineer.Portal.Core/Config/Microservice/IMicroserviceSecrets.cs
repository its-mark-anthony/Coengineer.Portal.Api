namespace Coengineer.Portal.Core.Config
{
    public interface IMicroserviceSecrets
    {
        #region Database
        string DbHost { get; }

        string DbPort { get; }

        string DbHangfire { get; }

        string DbUser { get; }

        string DbPassword { get; }

        string DbPooling { get; }
        #endregion

        #region RabbitMq
        string RabbitMqHost { get; }

        string RabbitMqPort { get; }

        string RabbitMqUser { get; }

        string RabbitMqPassword { get; }

        string RabbitMqRetryCount { get; }

        string RabbitMqExchange { get; }

        string RabbitMqQueueName { get; }

        string RabbitMqWebstompHost { get; }

        string RabbitMqWebstompPort { get; }

        string RabbitMqWebstompUser { get; }

        string RabbitMqWebstompPassword { get; }

        string RabbitMqWebstompTopic { get; }

        string RabbitMqWebstompSalt { get; }

        string RabbitMqWebstompRoutePrefix { get; }
        #endregion

        #region Authentication
        string JwtPublicKey { get; }

        string JwtValidAudience { get; }

        string JwtValidIssuer { get; }

        string JwtCookieName { get; }

        string JwtPrivateKey { get; }

        string JwtExpiryDays { get; }
        #endregion

        #region Azure CDN Assets
        string StorageAccountName { get; }

        string StorageAccountKey { get; }

        string StorageEndpointSuffix { get; }

        string StorageCdnHost { get; }
        #endregion

        #region Hashing
        string HashIdSalt { get; }
        #endregion

        #region Redis Cache
        string RedisHost { get; }

        string RedisPort { get; }

        string RedisUser { get; }

        string RedisPassword { get; }
        #endregion

        #region GrowthBook
        string GrowthBookUrl { get; }
        #endregion

        #region ApiUrls
        string ApiAuthUrl { get; }

        string ApiAdminUrl { get; }

        string ApiEngineeringDbUrl { get; }
        #endregion

        #region SMTP Emailing
        string SmtpServer { get; }

        string SmtpPort { get; }

        string SmtpFrom { get; }

        string SmtpUser { get; }

        string SmtpPassword { get; }
        #endregion

        #region Sentry
        string SentryAuthDsn { get; }

        string SentryAdminDsn { get; }

        string SentryEngineeringDsn { get; }
        #endregion

        #region Nager Date API Url
        string NagerDateApiUrl { get; }
        #endregion
    }
}
