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
            services.AddScoped<IApprovalService, ApprovalService>();
            services.AddScoped<IApprovalPathService, ApprovalPathService>();
            services.AddScoped<IApprovalHistoryService, ApprovalHistoryService>();
            services.AddScoped<IModuleService, ModuleService>();
            services.AddScoped<IReportsService, ReportsService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IPositionService, PositionService>();
            services.AddScoped<IProjectManagerService, ProjectManagerService>();
            services.AddScoped<IJobService, JobService>();

            return services;
        }
    }
}
