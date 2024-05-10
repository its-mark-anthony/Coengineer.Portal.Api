using System;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.EventBus.RabbitMQ;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace Coengineer.Portal.Core
{
    public static class CoreEventbusConfiguration
    {
        public static IServiceCollection ConfigureBaseEventBus(this IServiceCollection services, Func<ICoreEventbusOptions> options)
        {
            var environmentSettings = options();

            services.AddSingleton<IRabbitMqConnectionManager, RabbitMQConnectionManager>(service =>
            {
                var logger = service.GetRequiredService<ILogger<RabbitMQConnectionManager>>();

                var connectionFactory = new ConnectionFactory()
                {
                    HostName = environmentSettings.RabbitMqHost,
                    UserName = environmentSettings.RabbitMqUser,
                    Password = environmentSettings.RabbitMqPassword,
                    Port = AmqpTcpEndpoint.UseDefaultPort,
                    DispatchConsumersAsync = true,
                    VirtualHost = ConnectionFactory.DefaultVHost
                };

                int.TryParse(environmentSettings.RabbitMqRetryCount, out var retryCount);
                return new RabbitMQConnectionManager(connectionFactory, logger, retryCount);
            });

            services.AddSingleton<IEventSubscriptionsManager, EventSubscriptionsManager>();
            services.AddSingleton<IEventBus, EventBusRabbitMQ>(service =>
            {
                var logger = service.GetRequiredService<ILogger<EventBusRabbitMQ>>();
                var rabbitMQConnection = service.GetRequiredService<IRabbitMqConnectionManager>();
                var eventBusSubscription = service.GetRequiredService<IEventSubscriptionsManager>();
                var scopeFactory = service.GetRequiredService<IServiceScopeFactory>();
                int.TryParse(environmentSettings.RabbitMqRetryCount, out var retryCount);

                return new EventBusRabbitMQ(
                    rabbitMQConnection,
                    logger,
                    eventBusSubscription,
                    scopeFactory,
                    environmentSettings.RabbitMqExchange,
                    environmentSettings.RabbitMqQueueName,
                    retryCount);
            });
            return services;
        }
    }
}
