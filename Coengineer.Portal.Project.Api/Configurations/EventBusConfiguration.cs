using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.EventBus.RabbitMQ;
using Coengineer.Portal.Project.Service;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace Coengineer.Portal.Project.Api
{
    public static class EventBusConfiguration
    {
        public static IServiceCollection ConfigureEventBus(this IServiceCollection services)
        {
            var environmentSettings = services.BuildServiceProvider().GetRequiredService<IEnvironmentSettingsBase>();

            services.AddSingleton<IRabbitMqConnectionManager, RabbitMQConnectionManager>(service =>
            {
                var logger = service.GetRequiredService<ILogger<RabbitMQConnectionManager>>();

                var connectionFactory = new ConnectionFactory()
                {
                    HostName = environmentSettings.RabbitMqHost,
                    UserName = environmentSettings.RabbitMqUser,
                    Password = environmentSettings.RabbitMqPassword,
                    DispatchConsumersAsync = true
                };

                int.TryParse(environmentSettings.RabbitMqRetryCount, out var retryCount);
                return new RabbitMQConnectionManager(connectionFactory, logger, retryCount);
            });

            services.AddSingleton<IEventBus, EventBusRabbitMQ>(service =>
            {
                var logger = service.GetRequiredService<ILogger<EventBusRabbitMQ>>();
                var rabbitMQConnection = service.GetRequiredService<IRabbitMqConnectionManager>();
                var eventBusSubscription = service.GetRequiredService<IEventSubscriptionsManager>();

                return new EventBusRabbitMQ(rabbitMQConnection, logger, eventBusSubscription, service, environmentSettings.RabbitMqQueueName);
            });

            services.AddSingleton<IEventSubscriptionsManager, EventSubscriptionsManager>();
            return services;
        }

        public static IServiceCollection ConfigureEventHandlers(this IServiceCollection services)
        {
            services.AddTransient<ProjectOrderCreateEventHandler>();
            services.AddTransient<OrderCreateEventHandler>();
            return services;
        }

        public static IServiceCollection ConfigureEventSubscribers(this IServiceCollection services)
        {
            var eventBus = services.BuildServiceProvider().GetRequiredService<IEventBus>();

            eventBus.Subscribe<OrderCreateEvent, ProjectOrderCreateEventHandler>();
            eventBus.Subscribe<OrderCreateEvent, OrderCreateEventHandler>();
            return services;
        }
    }
}
