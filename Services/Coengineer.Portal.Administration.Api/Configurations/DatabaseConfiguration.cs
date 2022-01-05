using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Administration.DataLayer;
using Microsoft.Extensions.DependencyInjection;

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
                var userContextService = provider.GetRequiredService<IUserContextService>();
                return new AdministrationDbContext(dbConnectionService, userContextService);
            });
            services.BuildServiceProvider()
                .GetService<AdministrationDbContext>()
                .UpdateDatabaseMigration();

            return services;
        }
    }
}
