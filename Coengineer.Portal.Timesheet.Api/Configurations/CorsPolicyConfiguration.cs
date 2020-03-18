using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Timesheet.Api
{
    public static class CorsPolicyConfiguration
    {
        public static IServiceCollection ConfigureCorsPolicy(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy(
                    ApiConstants.TimesheetCorsPolicyName,
                    builder =>
                    {
                        builder.SetIsOriginAllowed((origin) => { return true; });
                        builder.AllowAnyMethod();
                        builder.AllowAnyHeader();
                        builder.AllowCredentials();
                    });
            });

            return services;
        }
    }
}
