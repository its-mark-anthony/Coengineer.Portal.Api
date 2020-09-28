using Coengineer.Portal.Administration.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Administration.Api
{
    public static class ServicesConfiguration
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IApproverService, ApproverService>();
            services.AddScoped<IApprovalPathService, ApprovalPathService>();
            services.AddScoped<IModuleService, ModuleService>();
            services.AddScoped<IReportsService, ReportsService>();
            services.AddScoped<IReportColumnGroupService, ReportColumnGroupService>();
            services.AddScoped<IReportColumnsService, ReportColumnsService>();
            services.AddScoped<IReportFilterColumnGroupService, ReportFilterColumnGroupService>();
            services.AddScoped<IReportFilterService, ReportFilterService>();
            services.AddScoped<IModuleTemplateService, ModuleTemplateService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IPositionService, PositionService>();
            services.AddScoped<IProjectManagerService, ProjectManagerService>();

            return services;
        }
    }
}
