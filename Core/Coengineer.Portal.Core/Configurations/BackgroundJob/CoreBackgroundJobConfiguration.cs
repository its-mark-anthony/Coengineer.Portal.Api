using System;
using Coengineer.Portal.BackgroundJob;
using Microsoft.Extensions.DependencyInjection;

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

            services.AddSingleton<IBackgroundJobEvent, BackgroundJobEvent>();
            services.BuildServiceProvider()
                .GetService<IBackgroundJobEvent>()
                .Subscribe(services);

            services.AddSingleton<IBackgroundJobService, BackgroundJobService>();

            return services;
        }
    }
}
