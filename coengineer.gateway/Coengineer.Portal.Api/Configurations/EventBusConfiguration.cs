using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Api
{
    public static class EventBusConfiguration
    {
        public static IServiceCollection ConfigureEventBus(this IServiceCollection services, IMicroserviceSecrets secretsConfig)
        {
            services.ConfigureBaseEventBus(() =>
            {
                return new CoreEventbusOptions()
                {
                    RabbitMqHost = secretsConfig.RabbitMqHost,
                    RabbitMqUser = secretsConfig.RabbitMqUser,
                    RabbitMqPassword = secretsConfig.RabbitMqPassword,
                    RabbitMqQueueName = $"{secretsConfig.RabbitMqQueueName}-gateway",
                    RabbitMqRetryCount = secretsConfig.RabbitMqRetryCount,
                    RabbitMqExchange = secretsConfig.RabbitMqExchange
                };
            });
            return services;
        }

        public static IServiceCollection ConfigureEventHandlers(this IServiceCollection services)
        {
            return services;
        }

        public static IServiceCollection ConfigureEventSubscribers(this IServiceCollection services)
        {
            return services;
        }
    }
}
