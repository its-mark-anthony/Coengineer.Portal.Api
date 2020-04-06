using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.User.Api
{
    public static class ControllerConfiguration
    {
        public static IServiceCollection ConfigureControllers(this IServiceCollection services)
        {
            services.AddControllers()
                    .AddJsonOptions(options =>
                    {
                        options.JsonSerializerOptions.AllowTrailingCommas = false;
                    });

            return services;
        }
    }
}
