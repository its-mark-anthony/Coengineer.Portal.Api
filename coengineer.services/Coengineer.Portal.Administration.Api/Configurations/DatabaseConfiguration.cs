using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Coengineer.Portal.Administration.Api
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
                    Database = "portal-administration",
                    User = secretsConfig.DbUser,
                    Password = secretsConfig.DbPassword
                }
            );

            services.AddTransient(provider =>
            {
                var dbConnectionService = provider.GetRequiredService<IDbConfig>();
                var userContext = provider.GetRequiredService<IUserContext>();
                return new AdministrationDbContext(dbConnectionService, userContext);
            });

            services.AddTransient<IDbMigration, AdministrationDbMigration>();
            services.BuildServiceProvider().GetService<IDbMigration>().ExecuteMigration();

            services.ConfigureQueryDatabase("Coengineer.Portal.Administration.DataLayer");
            services.ConfigureCommandDatabase("Coengineer.Portal.Administration.DataLayer");

            return services;
        }
    }
}
