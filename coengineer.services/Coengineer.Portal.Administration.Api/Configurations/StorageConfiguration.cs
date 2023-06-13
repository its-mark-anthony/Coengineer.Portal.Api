using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Administration.Api
{
    public static class StorageConfiguration
    {
        public static IServiceCollection ConfigureStorage(this IServiceCollection services, IMicroserviceSecrets secretsConfig)
        {
            services.ConfigureCoreStorage(() =>
            {
                return new CoreStorageOptions()
                {
                    AccessKey = secretsConfig.StorageAccountKey,
                    AccessName = secretsConfig.StorageAccountName,
                    EndpointSuffix = secretsConfig.StorageEndpointSuffix,
                    CdnHost = secretsConfig.StorageCdnHost
                };
            });
            return services;
        }
    }
}
