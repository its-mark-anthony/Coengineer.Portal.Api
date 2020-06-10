using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Core
{
    public static class CoreControllerConfiguration
    {
        public static IServiceCollection ConfigureCoreController(this IServiceCollection services)
        {
            services.AddControllers()
                    .AddNewtonsoftJson(options => 
                        SerializerUtility.GetJsonSerializerSettings(options.SerializerSettings));
            return services;
        }
    }
}
