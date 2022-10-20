using Coengineer.Portal.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Administration.Api
{
    public static class FeatureManagementConfiguration
    {
        public static IServiceCollection ConfigureFeatureManagement(this IServiceCollection services)
        {
            var environment = services
                .BuildServiceProvider()
                .GetRequiredService<IEnvironmentSettingsBase>();

            services.ConfigureCoreFeature(() =>
            {
                return new CoreFeatureOptions()
                {
                    ApiUrl = environment.GrowthBookUrl
                };
            });
            return services;
        }
    }
}
