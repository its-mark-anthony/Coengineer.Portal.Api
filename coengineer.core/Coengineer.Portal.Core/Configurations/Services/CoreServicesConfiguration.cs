using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Core
{
    public static class CoreServicesConfiguration
    {
        public static IServiceCollection ConfigureCoreServices<TService>(
            this IServiceCollection services, 
            string assemblyName)
        {
            services.RegisterAssemblies<TService>(assemblyName, DependencyLifetime.Scoped);
            return services;
        }
    }
}
