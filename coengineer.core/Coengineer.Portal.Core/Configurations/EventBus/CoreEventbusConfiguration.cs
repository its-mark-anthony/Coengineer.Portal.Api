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

            // Configure amqp connections for microservice events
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

                _ = int.TryParse(environmentSettings.RabbitMqPort, out var port);
                if (port == AmqpTcpEndpoint.DefaultAmqpSslPort)
                {
                    connectionFactory.Ssl = new SslOption()
                    {
                        Enabled = true,
                        ServerName = environmentSettings.RabbitMqHost
                    };
                }

                _ = int.TryParse(environmentSettings.RabbitMqRetryCount, out var retryCount);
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

            // Configure stomp connections for jobs
            services.AddSingleton<IRabbitStompConnectionManager, RabbitMqStompConnection>(service =>
            {
                var logger = service.GetRequiredService<ILogger<RabbitMqStompConnection>>();
                _ = int.TryParse(environmentSettings.RabbitMqRetryCount, out var retryCount);

                var stompConnection = new RabbitStompConfig()
                {
                    Host = environmentSettings.RabbitMqWebstompHost,
                    User = environmentSettings.RabbitMqWebstompUser,
                    Password = environmentSettings.RabbitMqWebstompPassword
                };
                return new RabbitMqStompConnection(logger, stompConnection, retryCount);
            });

            services.AddSingleton<IEventBusJob, EventBusJobRabbitMQ>(service =>
            {
                var logger = service.GetRequiredService<ILogger<EventBusJobRabbitMQ>>();
                var stompConnection = service.GetRequiredService<IRabbitStompConnectionManager>();
                _ = int.TryParse(environmentSettings.RabbitMqRetryCount, out var retryCount);

                return new EventBusJobRabbitMQ(stompConnection, logger, retryCount);
            });

            return services;
        }
    }
}
