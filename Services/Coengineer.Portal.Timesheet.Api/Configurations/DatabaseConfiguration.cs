using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.DataLayer;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Timesheet.Api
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
                return new TimesheetDbContext(dbConnectionService, userContext);
            });
            services.BuildServiceProvider().GetService<TimesheetDbContext>().UpdateDatabaseMigration();

            return services;
        }
    }
}
