using Coengineer.Portal.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Accounting.Api
{
    public static class EnvironmentConfiguration
    {
        public static IServiceCollection ConfigureEnvironment(this IServiceCollection services)
        {
            services.AddSingleton<IEnvironmentSettingsBase, EnvironmentSettingsBase>();
            return services;
        }
    }
}
