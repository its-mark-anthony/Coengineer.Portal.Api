using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Api
{
    public static class EnvironmentConfiguration
    {
        public static IServiceCollection ConfigureEnvironment(this IServiceCollection services)
        {
            services.AddSingleton<IEnvironmentSettings, EnvironmentSettings>();
            return services;
        }
    }
}
