using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Core
{
    public static class CoreLoggingConfiguration
    {
        public static IServiceCollection ConfigureCoreLogging<TService>(
            this IServiceCollection services,
            string assemblyName)
        {
            services.AddLogging(builder =>
            {
                builder.SetMinimumLevel(LogLevel.Trace);
                builder.AddFilter("Microsoft", LogLevel.Warning);
                builder.AddFilter("System", LogLevel.Error);
                builder.AddFilter("Engine", LogLevel.Warning);
            });
            return services;
        }
    }
}
