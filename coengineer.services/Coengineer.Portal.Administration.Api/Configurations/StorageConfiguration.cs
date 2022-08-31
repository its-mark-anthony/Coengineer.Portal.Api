using Coengineer.Portal.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Administration.Api
{
    public static class StorageConfiguration
    {
        public static IServiceCollection ConfigureStorage(this IServiceCollection services)
        {
            var environment = services
                .BuildServiceProvider()
                .GetRequiredService<IEnvironmentSettingsBase>();

            services.ConfigureCoreStorage(() =>
            {
                return new CoreStorageOptions()
                {
                    AccessKey = environment.StorageAccountKey,
                    AccessName = environment.StorageAccountName,
                    EndpointSuffix = environment.StorageEndpointSuffix,
                    CdnHost = environment.StorageCdnHost
                };
            });
            return services;
        }
    }
}
