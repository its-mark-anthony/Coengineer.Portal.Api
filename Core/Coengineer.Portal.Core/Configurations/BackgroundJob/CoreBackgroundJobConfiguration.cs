using System;
using Coengineer.Portal.BackgroundJob;
using Hangfire;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Core
{
    public static class CoreBackgroundJobConfiguration
    {
        public static IServiceCollection ConfigureCoreBackgroundJob(
            this IServiceCollection services,
            Func<ICoreBackgroundJobOptions> options)
        {
            var environment = options();

            services.AddSingleton<IBackgroundJobConfig, BackgroundJobConfig>(service =>
            {
                return new BackgroundJobConfig()
                {
                    Host = environment.Host,
                    Port = Convert.ToUInt16(environment.Port),
                    Database = environment.Database,
                    User = environment.User,
                    Password = environment.Password
                };
            });

            services.AddSingleton<IBackgroundJobSubscriptions, BackgroundJobSubscriptions>();
            services.AddSingleton<IBackgroundJobService, BackgroundJobService>(service =>
            {
                var backgroundJobConfig = service.GetRequiredService<IBackgroundJobConfig>();
                return new BackgroundJobService(services, backgroundJobConfig);
            });
            services.BuildServiceProvider()
                .GetService<IBackgroundJobService>()
                .Register();

            services.AddSingleton<IBackgroundJobEventBus, BackgroundJobEventBus>(service =>
            {
                var backgroundJobConfig = service.GetRequiredService<IBackgroundJobConfig>();
                var backgroundJobSubs = service.GetRequiredService<IBackgroundJobSubscriptions>();
                //var backgroundJobClient = service.GetRequiredService<IBackgroundJobClient>();
                var serviceScopeFactory = service.GetRequiredService<IServiceScopeFactory>();
                var logger = service.GetRequiredService<ILogger<BackgroundJobEventBus>>();

                return new BackgroundJobEventBus(
                    serviceScopeFactory, 
                    services, 
                    //backgroundJobClient,
                    logger, 
                    backgroundJobConfig, 
                    backgroundJobSubs);
            });
            return services;
        }
    }
}
