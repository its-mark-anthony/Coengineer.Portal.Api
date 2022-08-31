using System;
using Coengineer.Portal.Caching;
using Coengineer.Portal.Caching.Redis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Core
{
    public static class CoreCacheConfiguration
    {
        public static IServiceCollection ConfigureCoreCache(
            this IServiceCollection services,
            Func<ICoreCacheOptions> options)
        {
            var environmentSettings = options();

            services.AddSingleton<ICacheConfig, CacheConfig>(service =>
            {
                return new CacheConfig()
                {
                    Host = environmentSettings.Host,
                    Port = environmentSettings.Port,
                    User = environmentSettings.User,
                    Password = environmentSettings.Password,
                    MaxStoreTimeInHour = environmentSettings.MaxStoreTimeInHour
                };
            });

            services.AddSingleton<ICacheOperation, RedisCacheOperation>(service =>
            {
                var logger = service.GetRequiredService<ILogger<RedisCacheOperation>>();
                var config = service.GetRequiredService<ICacheConfig>();
                return new RedisCacheOperation(config, logger);
            });
            return services;
        }
    }
}
