using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Timesheet.Api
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
