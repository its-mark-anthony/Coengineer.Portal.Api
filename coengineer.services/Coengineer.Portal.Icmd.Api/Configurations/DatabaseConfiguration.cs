using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Icmd.DataLayer;
using Microsoft.Extensions.DependencyInjection;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Icmd.Api
{
    public static class DatabaseConfiguration
    {
        public static IServiceCollection ConfigureDatabase(this IServiceCollection services)
        {
            var environmentSettings = services.BuildServiceProvider().GetService<IEnvironmentSettingsBase>();

            services.AddSingleton<IDbConfig, DbConfigBase>(
                config => new DbConfigBase()
                {
                    Host = environmentSettings.DbHost,
                    Port = Convert.ToUInt16(environmentSettings.DbPort),
                    Database = environmentSettings.DbName,
                    User = environmentSettings.DbUser,
                    Password = environmentSettings.DbPassword
                }
            );

            services.AddTransient(provider =>
            {
                var dbConnectionService = provider.GetRequiredService<IDbConfig>();
                var userContext = provider.GetRequiredService<IUserContext>();
                return new IcmdDbContext(dbConnectionService, userContext);
            });

            services.BuildServiceProvider()
                .GetService<IcmdDbContext>()
                .UpdateDatabaseMigration();

            services.ConfigureQueryDatabase("Coengineer.Portal.Icmd.DataLayer");
            services.ConfigureCommandDatabase("Coengineer.Portal.Icmd.DataLayer");

            return services;
        }
    }
}
