namespace Coengineer.Portal.Core.Config
{
    public class MicroserviceSecrets : IMicroserviceSecrets
    {
        public string DbHost { get; set; }

        public string DbPort { get; set; }

        public string DbHangfire { get; set; }

        public string DbUser { get; set; }

        public string DbPassword { get; set; }

        public string DbPooling { get; set; }

        public string JwtPublicKey { get; set; }

        public string JwtValidAudience { get; set; }

        public string JwtValidIssuer { get; set; }

        public string JwtCookieName { get; set; }

        public string JwtPrivateKey { get; set; }

        public string JwtExpiryDays { get; set; }

        public string StorageAccountName { get; set; }

        public string StorageAccountKey { get; set; }

        public string StorageEndpointSuffix { get; set; }

        public string StorageCdnHost { get; set; }

        public string HashIdSalt { get; set; }

        public string RedisHost { get; set; }

        public string RedisPort { get; set; }

        public string RedisUser { get; set; }

        public string RedisPassword { get; set; }

        public string GrowthBookUrl { get; set; }

        public string ApiAuthUrl { get; set; }

        public string ApiAdminUrl { get; set; }

        public string ApiEngineeringDbUrl { get; set; }

        public string SmtpServer { get; set; }

        public string SmtpPort { get; set; }

        public string SmtpFrom { get; set; }

        public string SmtpUser { get; set; }

        public string SmtpPassword { get; set; }

        public string SentryAuthDsn { get; set; }

        public string SentryAdminDsn { get; set; }

        public string SentryEngineeringDsn { get; set; }

        public string NagerDateApiUrl { get; set; }

        public string RabbitMqHost { get; set; }

        public string RabbitMqPort { get; set; }

        public string RabbitMqUser { get; set; }

        public string RabbitMqPassword { get; set; }

        public string RabbitMqRetryCount { get; set; }

        public string RabbitMqExchange { get; set; }

        public string RabbitMqQueueName { get; set; }

        public string RabbitMqWebstompHost { get; set; }

        public string RabbitMqWebstompPort { get; set; }

        public string RabbitMqWebstompUser { get; set; }

        public string RabbitMqWebstompPassword { get; set; }

        public string RabbitMqWebstompTopic { get; set; }

        public string RabbitMqWebstompSalt { get; set; }

        public string RabbitMqWebstompRoutePrefix { get; set; }
    }
}
