using Coengineer.Portal.Service;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Api
{
    public static class ServicesConfiguration
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            services.AddScoped<ITimesheetService, TimesheetService>();

            return services;
        }
    }
}
