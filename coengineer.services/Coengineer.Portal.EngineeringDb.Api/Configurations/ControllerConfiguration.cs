using Coengineer.Portal.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.EngineeringDb.Api
{
    public static class ControllerConfiguration
    {
        public static IServiceCollection ConfigureControllers(this IServiceCollection services)
        {
            services.ConfigureCoreController();
            return services;
        }
    }
}
