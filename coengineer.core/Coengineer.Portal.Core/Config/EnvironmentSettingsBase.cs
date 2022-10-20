using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class EnvironmentSettingsBase : IEnvironmentSettingsBase
    {
        public string DbHost => GetEnvVariable(EnvironmentConstants.DbHost);

        public string DbPort => GetEnvVariable(EnvironmentConstants.DbPort);

        public string DbName => GetEnvVariable(EnvironmentConstants.DbName);

        public string DbHangfire => GetEnvVariable(EnvironmentConstants.DbHangfire);

        public string DbUser => GetEnvVariable(EnvironmentConstants.DbUser);

        public string DbPassword => GetEnvVariable(EnvironmentConstants.DbPassword);

        public string DbPooling => GetEnvVariable(EnvironmentConstants.DbPooling);

        public string RabbitMqHost => GetEnvVariable(EnvironmentConstants.RabbitMqHost);

        public string RabbitMqUser => GetEnvVariable(EnvironmentConstants.RabbitMqUser);

        public string RabbitMqPassword => GetEnvVariable(EnvironmentConstants.RabbitMqPassword);

        public string RabbitMqRetryCount => GetEnvVariable(EnvironmentConstants.RabbitMqRetryCount);

        public string RabbitMqExchange => GetEnvVariable(EnvironmentConstants.RabbitMqExchange);

        public string RabbitMqQueueName => GetEnvVariable(EnvironmentConstants.RabbitMqQueueName);

        public string RabbitMqWebstompHost => GetEnvVariable(EnvironmentConstants.RabbitMqWebstompHost);

        public string RabbitMqWebstompTopic => GetEnvVariable(EnvironmentConstants.RabbitMqWebstompTopic);

        public string RabbitMqWebstompSalt => GetEnvVariable(EnvironmentConstants.RabbitMqWebstompSalt);

        public string RabbitMqWebstompRoutePrefix => GetEnvVariable(EnvironmentConstants.RabbitMqWebstompRoutePrefix);

        public string JwtPublicKey => GetEnvVariable(EnvironmentConstants.JwtPublicKey);

        public string JwtValidAudience => GetEnvVariable(EnvironmentConstants.JwtValidAudience);

        public string JwtValidIssuer => GetEnvVariable(EnvironmentConstants.JwtValidIssuer);

        public string JwtCookieName => GetEnvVariable(EnvironmentConstants.JwtCookieName);

        public string JwtPrivateKey => GetEnvVariable(EnvironmentConstants.JwtPrivateKey);

        public string JwtExpiryDays => GetEnvVariable(EnvironmentConstants.JwtExpiryDays);

        public string StorageAccountName => GetEnvVariable(EnvironmentConstants.StorageAccountName);

        public string StorageAccountKey => GetEnvVariable(EnvironmentConstants.StorageAccountKey);

        public string StorageEndpointSuffix => GetEnvVariable(EnvironmentConstants.StorageEndpointSuffix);

        public string StorageCdnHost => GetEnvVariable(EnvironmentConstants.StorageCdnHost);

        public string HashIdSalt => GetEnvVariable(EnvironmentConstants.HashIdSalt);

        public string RedisHost => GetEnvVariable(EnvironmentConstants.RedisHost);

        public string RedisPort => GetEnvVariable(EnvironmentConstants.RedisPort);

        public string RedisUser => GetEnvVariable(EnvironmentConstants.RedisUser);

        public string RedisPassword => GetEnvVariable(EnvironmentConstants.RedisPassword);

        public string GrowthBookUrl => GetEnvVariable(EnvironmentConstants.GrowthBookUrl);

        protected static string GetEnvVariable(string environmentKey)
        {
            try
            {
                var environmentValue = Environment.GetEnvironmentVariable(environmentKey).Trim();
                return environmentValue;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
