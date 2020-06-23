using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Administration.Api
{
    public static class ServicesConfiguration
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IApproverService, ApproverService>();
            services.AddScoped<IApprovalPathService, ApprovalPathService>();
            services.AddScoped<IModuleService, ModuleService>();
            services.AddScoped<IReportsService, ReportsService>();
            services.AddScoped<IReportColumnsService, ReportColumnsService>();

            return services;
        }
    }
}
