using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.EventBus.RabbitMQ;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api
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
                    RabbitMqRetryCount = environmentSettings.RabbitMqRetryCount,
                    RabbitMqExchange = environmentSettings.RabbitMqExchange
                };
            });

            services.AddSingleton<IEventBusJob, EventBusJobRabbitMQ>(service =>
            {
                var logger = service.GetRequiredService<ILogger<EventBusJobRabbitMQ>>();
                var rabbitMQConnection = service.GetRequiredService<IRabbitMqConnectionManager>();
                _ = int.TryParse(environmentSettings.RabbitMqRetryCount, out var retryCount);

                return new EventBusJobRabbitMQ(
                    rabbitMQConnection,
                    logger,
                    ApiConstants.JobDefaultTopic,
                    retryCount);
            });

            return services;
        }

        public static IServiceCollection ConfigureEventHandlers(this IServiceCollection services)
        {
            services.AddTransient<GenerateReportEvent>();
            return services;
        }

        public static IServiceCollection ConfigureEventSubscribers(this IServiceCollection services)
        {
            var eventBus = services.BuildServiceProvider().GetRequiredService<IEventBus>();

            eventBus.Subscribe<GenerateReportEvent, GenerateReportEventHandler>();
            return services;
        }
    }
}
