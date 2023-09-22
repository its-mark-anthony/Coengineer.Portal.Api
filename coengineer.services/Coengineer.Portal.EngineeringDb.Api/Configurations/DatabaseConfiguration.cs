using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Coengineer.Portal.EngineeringDb.DataLayer;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Coengineer.Portal.EngineeringDb.Api
{
    public static class DatabaseConfiguration
    {
        public static IServiceCollection ConfigureDatabase(this IServiceCollection services, IMicroserviceSecrets secretsConfig)
        {
            services.AddSingleton<IDbConfig, DbConfigBase>(
                config => new DbConfigBase()
                {
                    Host = secretsConfig.DbHost,
                    Port = Convert.ToUInt16(secretsConfig.DbPort),
                    Database = "portal-engineeringdb",
                    User = secretsConfig.DbUser,
                    Password = secretsConfig.DbPassword
                }
            );

            services.AddTransient(provider =>
            {
                var dbConnectionService = provider.GetRequiredService<IDbConfig>();
                var userContext = provider.GetRequiredService<IUserContext>();
                return new EngineeringDbContext(dbConnectionService, userContext);
            });

            services.AddTransient<IDbMigration, EngineeringDbMigration>();
            services.BuildServiceProvider().GetService<IDbMigration>().ExecuteMigration();

            services.ConfigureQueryDatabase("Coengineer.Portal.EngineeringDb.DataLayer");
            services.ConfigureCommandDatabase("Coengineer.Portal.EngineeringDb.DataLayer");

            return services;
        }
    }
}
