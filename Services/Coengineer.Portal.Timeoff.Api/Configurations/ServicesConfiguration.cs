using Coengineer.Portal.Timeoff.Service;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Timeoff.Api
{
    public static class ServicesConfiguration
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            services.AddScoped<ITimeoffService, TimeoffService>();
            services.AddScoped<ITimeoffApprovalHistoryService, TimeoffApprovalHistoryService>();

            return services;
        }
    }
}
