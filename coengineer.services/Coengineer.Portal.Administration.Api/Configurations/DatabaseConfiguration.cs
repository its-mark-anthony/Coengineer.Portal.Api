using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Administration.DataLayer;
using Microsoft.Extensions.DependencyInjection;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Api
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
                return new AdministrationDbContext(dbConnectionService, userContext);
            });

            services.BuildServiceProvider()
                .GetService<AdministrationDbContext>()
                .UpdateDatabaseMigration();

            services.ConfigureQueryDatabase("Coengineer.Portal.Administration.DataLayer");
            services.ConfigureCommandDatabase("Coengineer.Portal.Administration.DataLayer");

            return services;
        }
    }
}
