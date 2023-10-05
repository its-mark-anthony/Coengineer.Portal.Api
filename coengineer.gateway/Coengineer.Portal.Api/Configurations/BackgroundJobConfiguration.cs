using Coengineer.Portal.ApiClient;
using Coengineer.Portal.BackgroundJob;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Coengineer.Portal.Api
{
    public static class BackgroundJobConfiguration
    {
        public static IServiceCollection ConfigureBackgroundJob(this IServiceCollection services, IMicroserviceSecrets secretsConfig)
        {
            services.ConfigureCoreBackgroundJob(() =>
            {
                return new CoreBackgroundJobOptions()
                {
                    Host = secretsConfig.DbHost,
                    Port = Convert.ToUInt16(secretsConfig.DbPort),
                    Database = secretsConfig.DbHangfire,
                    User = secretsConfig.DbUser,
                    Password = secretsConfig.DbPassword
                };
            });

            // Create subscribers for background job
            services.AddTransient<ExportReportBackgroundJobHandler>();

            return services;
        }

        public static IApplicationBuilder UseBackgroundJobs(this IApplicationBuilder application)
        {
            var backgroundJobEvent = application.ApplicationServices
                .GetRequiredService<IBackgroundJobEventBus>();

            backgroundJobEvent.Subscribe<ExportReportBackgroundJob, ExportReportBackgroundJobHandler>();
            return application;
        }
    }
}
