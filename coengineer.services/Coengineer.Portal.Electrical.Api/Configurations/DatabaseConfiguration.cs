using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Electrical.DataLayer;
using Microsoft.Extensions.DependencyInjection;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Electrical.Api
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
                return new ElectricalDbContext(dbConnectionService, userContext);
            });

            services.BuildServiceProvider()
                .GetService<ElectricalDbContext>()
                .UpdateDatabaseMigration();

            services.ConfigureQueryDatabase("Coengineer.Portal.Electrical.DataLayer");
            services.ConfigureCommandDatabase("Coengineer.Portal.Electrical.DataLayer");

            return services;
        }
    }
}
