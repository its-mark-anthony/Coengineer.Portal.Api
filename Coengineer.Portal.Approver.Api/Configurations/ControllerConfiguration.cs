using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Approver.Api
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
