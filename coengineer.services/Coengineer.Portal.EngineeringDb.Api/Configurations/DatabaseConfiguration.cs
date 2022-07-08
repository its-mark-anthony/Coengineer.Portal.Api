using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.EngineeringDb.DataLayer;
using Microsoft.Extensions.DependencyInjection;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.Api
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
                return new EngineeringDbContext(dbConnectionService, userContext);
            });

            services.BuildServiceProvider()
                .GetService<EngineeringDbContext>()
                .UpdateDatabaseMigration();

            services.ConfigureQueryDatabase("Coengineer.Portal.EngineeringDb.DataLayer");
            services.ConfigureCommandDatabase("Coengineer.Portal.EngineeringDb.DataLayer");

            return services;
        }
    }
}
