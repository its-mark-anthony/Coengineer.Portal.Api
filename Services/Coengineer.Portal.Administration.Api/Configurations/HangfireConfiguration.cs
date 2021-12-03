using System;
using Coengineer.Portal.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Administration.Api
{
    public static class HangfireConfiguration
    {
        public static IServiceCollection ConfigureHangfire(this IServiceCollection services)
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
