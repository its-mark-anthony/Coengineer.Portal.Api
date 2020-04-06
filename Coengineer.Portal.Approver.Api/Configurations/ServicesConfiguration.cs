using Coengineer.Portal.Approver.Service;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Approver.Api
{
    public static class ServicesConfiguration
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            services.AddScoped<IApproverService, ApproverService>();
            services.AddScoped<IApprovalPathService, ApprovalPathService>();

            return services;
        }
    }
}
