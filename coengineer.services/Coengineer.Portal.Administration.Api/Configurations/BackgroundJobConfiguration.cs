using System;
using Coengineer.Portal.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Administration.Api
{
    public static class BackgroundJobConfiguration
    {
        public static IServiceCollection ConfigureBackgroundJobs(this IServiceCollection services)
        {
            var environment = services.BuildServiceProvider()
                .GetService<IEnvironmentSettingsBase>();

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

            return services;
        }
    }
}
