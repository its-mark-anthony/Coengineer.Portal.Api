using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.JobCore;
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
                    RabbitMqRetryCount = environmentSettings.RabbitMqRetryCount,
                    RabbitMqExchange = environmentSettings.RabbitMqExchange
                };
            });
            return services;
        }

        public static IServiceCollection ConfigureEventHandlers(this IServiceCollection services)
        {
            services.AddTransient<CreateApprovalHistoryEventHandler>();
            services.AddTransient<UpdateJobEventHandler>();
            services.AddTransient<UpdateApproverEventHandler>();

            return services;
        }

        public static IServiceCollection ConfigureEventSubscribers(this IServiceCollection services)
        {
            var eventBus = services.BuildServiceProvider().GetRequiredService<IEventBus>();

            eventBus.Subscribe<CreateApprovalHistoryEvent, CreateApprovalHistoryEventHandler>();
            eventBus.Subscribe<UpdateJobEvent, UpdateJobEventHandler>();
            eventBus.Subscribe<UpdateApproverEvent, UpdateApproverEventHandler>();

            return services;
        }
    }
}
