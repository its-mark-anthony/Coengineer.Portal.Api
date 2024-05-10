using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.EventBus.RabbitMQ;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.EngineeringDb.Api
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
                    RabbitMqPort = secretsConfig.RabbitMqPort,
                    RabbitMqQueueName = $"{secretsConfig.RabbitMqQueueName}-electrical",
                    RabbitMqRetryCount = secretsConfig.RabbitMqRetryCount,
                    RabbitMqExchange = secretsConfig.RabbitMqExchange,

                    RabbitMqWebstompHost = secretsConfig.RabbitMqWebstompHost,
                    RabbitMqWebstompUser = secretsConfig.RabbitMqWebstompUser,
                    RabbitMqWebstompPassword = secretsConfig.RabbitMqWebstompPassword,
                    RabbitMqWebstompPort = secretsConfig.RabbitMqWebstompPort,
                    RabbitMqWebstompRoutePrefix = secretsConfig.RabbitMqWebstompRoutePrefix,
                    RabbitMqWebstompSalt = secretsConfig.RabbitMqWebstompSalt,
                    RabbitMqWebstompTopic = secretsConfig.RabbitMqWebstompTopic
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
            var eventBus = services.BuildServiceProvider().GetRequiredService<IEventBus>();

            return services;
        }
    }
}
