using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Core
{
    public static class CoreControllerConfiguration
    {
        public static IServiceCollection ConfigureCoreController(this IServiceCollection services)
        {
            services.AddControllers()
                    .AddJsonOptions(options =>
                        SerializerUtility.GetJsonSerializerOptions(options.JsonSerializerOptions));
                    //.AddNewtonsoftJson(options => 
                    //    SerializerUtility.GetJsonSerializerSettings(options.SerializerSettings));
            return services;
        }
    }
}
