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

            return services;
        }
    }
}
