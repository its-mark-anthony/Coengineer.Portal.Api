using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.EventBus.RabbitMQ;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Api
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
                    RabbitMqQueueName = $"{secretsConfig.RabbitMqQueueName}-admin",
                    RabbitMqRetryCount = secretsConfig.RabbitMqRetryCount,
                    RabbitMqExchange = secretsConfig.RabbitMqExchange
                };
            });

            services.AddSingleton<IEventBusJob, EventBusJobRabbitMQ>(service =>
            {
                var logger = service.GetRequiredService<ILogger<EventBusJobRabbitMQ>>();
                var rabbitMQConnection = service.GetRequiredService<IRabbitMqConnectionManager>();
                _ = int.TryParse(secretsConfig.RabbitMqRetryCount, out var retryCount);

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
            services.AddTransient<NotifyJobEventHandler>();
            services.AddTransient<UpdateApproverEventHandler>();
            services.AddTransient<ExecuteApprovalActionEventHandler>();
            services.AddTransient<SaveAttachmentEventHandler>();
            return services;
        }

        public static IServiceCollection ConfigureEventSubscribers(this IServiceCollection services)
        {
            var eventBus = services.BuildServiceProvider().GetRequiredService<IEventBus>();

            eventBus.Subscribe<NotifyJobEvent, NotifyJobEventHandler>();
            eventBus.Subscribe<UpdateApproverEvent, UpdateApproverEventHandler>();
            eventBus.Subscribe<ExecuteApprovalActionEvent, ExecuteApprovalActionEventHandler>();
            eventBus.Subscribe<SaveAttachmentEvent, SaveAttachmentEventHandler>();
            return services;
        }
    }
}
