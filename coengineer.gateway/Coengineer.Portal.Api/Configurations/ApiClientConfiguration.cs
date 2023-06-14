using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Api
{
    public static class ApiClientConfiguration
    {
        public static IServiceCollection ConfigureApiClient(this IServiceCollection services, IMicroserviceSecrets secretsConfig)
        {
            services.AddSingleton<IApiClientConfig, ApiClientConfig>(service =>
            {
                return new ApiClientConfig()
                {
                    AdministrationUrl = secretsConfig.ApiAdminUrl,
                    EngineeringDbUrl = secretsConfig.ApiEngineeringDbUrl,
                };
            });

            services.AddSingleton<IHttpClientOptions, HttpClientOptions>();
            services.RegisterHttpClientServices<IApiClientBase>("Coengineer.Portal.ApiClient");

            services.AddSingleton<IReportGenerateDirector, ReportGenerateDirector>();

            return services;
        }
    }
}
