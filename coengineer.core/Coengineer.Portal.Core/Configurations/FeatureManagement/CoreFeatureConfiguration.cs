using System;
using Coengineer.Portal.FeatureManagement;
using Coengineer.Portal.FeatureManagement.GrowthBook;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Core
{
    public static class CoreFeatureConfiguration
    {
        public static IServiceCollection ConfigureCoreFeature(
            this IServiceCollection services,
            Func<ICoreFeatureOptions> options)
        {
            var environmentSettings = options();

            services.AddSingleton<IFeatureConfig, FeatureConfig>(service =>
            {
                return new FeatureConfig()
                {
                    ApiUrl = environmentSettings.ApiUrl
                };
            });

            services.AddHttpClient<IGrowthBookApiClient, GrowthBookApiClient>();

            services.AddSingleton<IFeatureOperation, GrowthBookOperation>(service =>
            {
                var logger = service.GetRequiredService<ILogger<GrowthBookOperation>>();
                var apiClient = service.GetRequiredService<IGrowthBookApiClient>();
                return new GrowthBookOperation(logger, apiClient);
            });
            return services;
        }
    }
}
