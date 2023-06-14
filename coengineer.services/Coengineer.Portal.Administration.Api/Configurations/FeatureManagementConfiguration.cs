using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Administration.Api
{
    public static class FeatureManagementConfiguration
    {
        public static IServiceCollection ConfigureFeatureManagement(this IServiceCollection services, IMicroserviceSecrets secretsConfig)
        {
            services.ConfigureCoreFeature(() =>
            {
                return new CoreFeatureOptions()
                {
                    ApiUrl = secretsConfig.GrowthBookUrl
                };
            });
            return services;
        }
    }
}
