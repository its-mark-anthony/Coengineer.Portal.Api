using System;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.BackgroundJob;
using Coengineer.Portal.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Api
{
    public static class BackgroundJobConfiguration
    {
        public static IServiceCollection ConfigureBackgroundJob(this IServiceCollection services)
        {
            var environment = services
                .BuildServiceProvider()
                .GetService<IEnvironmentSettings>();

            services.ConfigureCoreBackgroundJob(() =>
            {
                return new CoreBackgroundJobOptions()
                {
                    Host = environment.DbHost,
                    Port = Convert.ToUInt16(environment.DbPort),
                    Database = environment.DbHangfire,
                    User = environment.DbUser,
                    Password = environment.DbPassword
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
