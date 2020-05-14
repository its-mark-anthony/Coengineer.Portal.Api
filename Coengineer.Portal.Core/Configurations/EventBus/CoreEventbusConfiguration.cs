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
                    DispatchConsumersAsync = false,
                    ContinuationTimeout = new TimeSpan(10, 0, 0, 0),
                    RequestedConnectionTimeout = (int)new TimeSpan(0, 30, 0).TotalMilliseconds,
                    SocketReadTimeout = (int)new TimeSpan(0, 30, 0).TotalMilliseconds,
                    SocketWriteTimeout = (int)new TimeSpan(0, 30, 0).TotalMilliseconds,
                    HandshakeContinuationTimeout = new TimeSpan(0, 30, 0)
                };
                logger.LogInformation($"Connection: {connectionFactory.Endpoint.HostName} {connectionFactory.Endpoint.Port}");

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
    }
}
