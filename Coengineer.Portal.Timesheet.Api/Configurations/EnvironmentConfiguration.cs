using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Timesheet.Api
{
    public static class EnvironmentConfiguration
    {
        public static IServiceCollection ConfigureEnvironment(this IServiceCollection services)
        {
            services.AddSingleton<IEnvironmentSettings, EnvironmentSettings>();
            return services;
        }

        public static IEnvironmentSettings GetEnvironmentSettings(this IServiceCollection services)
        {
            return services.BuildServiceProvider().GetService<IEnvironmentSettings>();
        }
    }
}
