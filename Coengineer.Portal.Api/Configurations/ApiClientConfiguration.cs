using Coengineer.Portal.ApiClient;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Api
{
    public static class ApiClientConfiguration
    {
        public static IServiceCollection ConfigureApiClient(this IServiceCollection services)
        {
            services.AddSingleton<IApiClientConfig, ApiClientConfig>(service =>
            {
                var environmentConfig = service.GetRequiredService<IEnvironmentSettings>();
                return new ApiClientConfig()
                {
                    TimesheetUrl = environmentConfig.TimesheetUrl,
                    ProjectUrl = environmentConfig.ProjectUrl,
                    TimeoffUrl = environmentConfig.TimeoffUrl,
                    UserUrl = environmentConfig.UserUrl
                };
            });

            services.AddHttpClient<IApiUserService, ApiUserService>();
            services.AddHttpClient<IApiProjectService, ApiProjectService>();
            services.AddHttpClient<IApiTimesheetService, ApiTimesheetService>();
            services.AddHttpClient<IApiTimeoffService, ApiTimeoffService>();
            return services;
        }
    }
}
