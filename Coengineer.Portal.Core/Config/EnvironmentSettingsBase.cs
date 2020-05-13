using System;
using System.Reflection;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class EnvironmentSettingsBase : IEnvironmentSettingsBase
    {
        public string DbHost => GetEnvVariable(EnvironmentConstants.DbHost);

        public string DbPort => GetEnvVariable(EnvironmentConstants.DbPort);

        public string DbName => GetEnvVariable(EnvironmentConstants.DbName);

        public string DbUser => GetEnvVariable(EnvironmentConstants.DbUser);

        public string DbPassword => GetEnvVariable(EnvironmentConstants.DbPassword);

        public string DbPooling => GetEnvVariable(EnvironmentConstants.DbPooling);

        public string RabbitMqHost => GetEnvVariable(EnvironmentConstants.RabbitMqHost);

        public string RabbitMqUser => GetEnvVariable(EnvironmentConstants.RabbitMqUser);

        public string RabbitMqPassword => GetEnvVariable(EnvironmentConstants.RabbitMqPassword);

        public string RabbitMqRetryCount => GetEnvVariable(EnvironmentConstants.RabbitMqRetryCount);

        public string RabbitMqExchange => GetEnvVariable(EnvironmentConstants.RabbitMqExchange);

        public string RabbitMqQueueName => GetEnvVariable(EnvironmentConstants.RabbitMqQueueName);

        public string JwtPublicKey => GetEnvVariable(EnvironmentConstants.JwtPublicKey);

        public string JwtValidAudience => GetEnvVariable(EnvironmentConstants.JwtValidAudience);

        public string JwtValidIssuer => GetEnvVariable(EnvironmentConstants.JwtValidIssuer);

        public string JwtCookieName => GetEnvVariable(EnvironmentConstants.JwtCookieName);

        protected string GetEnvVariable(string environmentKey)
        {
            try
            {
                return Environment.GetEnvironmentVariable(environmentKey);
            }
            catch
            {
                return string.Empty;
            }
        }

        public void LogSettings()
        {
            Console.WriteLine("Environment Settings\n");
            Console.WriteLine("==================================================");

            PropertyInfo[] properties = typeof(EnvironmentSettingsBase).GetProperties();

            foreach (PropertyInfo property in properties)
            {
                var name = property.Name;
                if (name != "Item")
                {
                    var value = property.GetValue(this);

                    Console.WriteLine($"{name}: {value}\n");
                }
            }

            Console.WriteLine("==================================================\n");
        }
    }
}
