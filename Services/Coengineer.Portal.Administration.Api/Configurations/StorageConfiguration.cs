using Coengineer.Portal.Core;
using Coengineer.Portal.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Administration.Api
{
    public static class StorageConfiguration
    {
        public static IServiceCollection ConfigureStorage(this IServiceCollection services)
        {
            var environmentSettings = services
                .BuildServiceProvider()
                .GetRequiredService<IEnvironmentSettingsBase>();

            services.AddSingleton<IStorageConfig, StorageConfig>(service =>
            {
                return new StorageConfig()
                {
                    AccessKey = environmentSettings.StorageAccountKey,
                    AccessName = environmentSettings.StorageAccountName,
                    EndpointSuffix = environmentSettings.StorageEndpointSuffix,
                    CdnHost = environmentSettings.StorageCdnHost
                };
            });

            services.AddSingleton<IBlobStorage, BlobStorage>(service =>
            {
                var logger = service.GetRequiredService<ILogger<BlobStorage>>();
                var config = service.GetRequiredService<IStorageConfig>();
                return new BlobStorage(config, logger);
            });
            return services;
        }
    }
}
