using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Project.DataLayer;
using Coengineer.Portal.Project.DataLayer.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Project.Api
{
    public static class DatabaseConfiguration
    {
        public static IServiceCollection ConfigureDatabase(this IServiceCollection services, IEnvironmentSettings environmentSettings)
        {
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
                return new ProjectsDbContext(dbConnectionService);
            });

            services.AddScoped<DbContext, ProjectsDbContext>();
            services.AddScoped<IDbMigration, ProjectDbMigration>();
            services.BuildServiceProvider().GetService<IDbMigration>().StartDbMigration();

            return services;
        }
    }
}
