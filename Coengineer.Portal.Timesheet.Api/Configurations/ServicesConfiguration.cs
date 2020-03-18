using Coengineer.Portal.Core;
using Coengineer.Portal.Timesheet.Service;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Timesheet.Api
{
    public static class ServicesConfiguration
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            services.AddScoped<ITimesheetService, TimesheetService>();
            services.AddScoped<ITimesheetDailyService, TimesheetDailyService>();
            services.AddScoped<ITimesheetEntryService, TimesheetEntryService>();

            return services;
        }
    }
}
