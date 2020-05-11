using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Administration.Api
{
    public static class EventBusConfiguration
    {
        public static IServiceCollection ConfigureEventBus(this IServiceCollection services)
        {
            var environmentSettings = services.BuildServiceProvider().GetRequiredService<IEnvironmentSettingsBase>();

            services.ConfigureBaseEventBus(() =>
            {
                return new CoreEventbusOptions()
                {
                    RabbitMqHost = environmentSettings.RabbitMqHost,
                    RabbitMqUser = environmentSettings.RabbitMqUser,
                    RabbitMqPassword = environmentSettings.RabbitMqPassword,
                    RabbitMqQueueName = environmentSettings.RabbitMqQueueName,
                    RabbitMqRetryCount = environmentSettings.RabbitMqRetryCount
                };
            });
            return services;
        }

        public static IServiceCollection ConfigureEventHandlers(this IServiceCollection services)
        {
            // Add Event handlers here
            return services;
        }

        public static IServiceCollection ConfigureEventSubscribers(this IServiceCollection services)
        {
            //var eventBus = services.BuildServiceProvider().GetRequiredService<IEventBus>();
            // Add Event subscribers here
            return services;
        }
    }
}
