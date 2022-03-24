using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Core
{
    public static class CoreDatabaseConfiguration
    {
        public static IServiceCollection ConfigureQueryDatabase(
            this IServiceCollection services,
            string assemblyName)
        {
            services.RegisterAssemblies<IDbQuery2>(assemblyName, DependencyLifetime.Transient);
            return services;
        }

        public static IServiceCollection ConfigureCommandDatabase(
            this IServiceCollection services,
            string assemblyName)
        {
            services.RegisterAssemblies<IDbCommand2>(assemblyName, DependencyLifetime.Transient);
            return services;
        }
    }
}
