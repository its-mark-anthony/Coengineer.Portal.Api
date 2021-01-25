using Coengineer.Portal.Timesheet.Domain;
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
            services.AddScoped<ITimesheetApprovalHistoryService, TimesheetApprovalHistoryService>();

            services.AddScoped<ITimeoffService, TimeoffService>();
            services.AddScoped<ITimeoffApprovalHistoryService, TimeoffApprovalHistoryService>();

            return services;
        }
    }
}
