using System;
using Coengineer.Portal.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Core
{
    public static class CoreStorageConfiguration
    {
        public static IServiceCollection ConfigureCoreStorage(
            this IServiceCollection services, 
            Func<ICoreStorageOptions> options)
        {
            var environmentSettings = options();

            services.AddSingleton<IStorageConfig, StorageConfig>(service =>
            {
                return new StorageConfig()
                {
                    AccessKey = environmentSettings.AccessKey,
                    AccessName = environmentSettings.AccessName,
                    EndpointSuffix = environmentSettings.EndpointSuffix,
                    CdnHost = environmentSettings.CdnHost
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
