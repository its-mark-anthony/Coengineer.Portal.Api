using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Coengineer.Portal.EventBus;
using Microsoft.Extensions.DependencyInjection;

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
                    RabbitMqPort = secretsConfig.RabbitMqPort,
                    RabbitMqQueueName = $"{secretsConfig.RabbitMqQueueName}-admin",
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
