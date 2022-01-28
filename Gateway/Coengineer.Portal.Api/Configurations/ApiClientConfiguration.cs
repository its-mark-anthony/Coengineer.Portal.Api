using System.Reflection;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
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
                    AdministrationUrl = environmentConfig.AdministrationUrl,
                    AccountingUrl = environmentConfig.AccountingUrl
                };
            });
            services.AddSingleton<IHttpClientOptions, HttpClientOptions>();

            services.RegisterHttpClientServices<IApiClientBase>(
                "Coengineer.Portal.ApiClient");

            services.AddSingleton<IReportGenerateDirector, ReportGenerateDirector>();

            return services;
        }
    }
}
