using Coengineer.Portal.User.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.User.Api
{
    public static class ServicesConfiguration
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IApproverService, ApproverService>();
            services.AddScoped<IApprovalPathService, ApprovalPathService>();
            services.AddScoped<IApprovalMappingService, ApprovalMappingService>();

            return services;
        }
    }
}
