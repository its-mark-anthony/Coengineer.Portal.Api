using Coengineer.Portal.Caching;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Coengineer.Portal.Administration.Api
{
    public static class CacheConfiguration
    {
        public static IServiceCollection ConfigureCache(this IServiceCollection services, IMicroserviceSecrets secretsConfig)
        {
            services.ConfigureCoreCache(() =>
            {
                return new CoreCacheOptions()
                {
                    Host = secretsConfig.RedisHost,
                    Port = Convert.ToUInt16(secretsConfig.RedisPort),
                    User = secretsConfig.RedisUser,
                    Password = secretsConfig.RedisPassword,
                    MaxStoreTimeInHour = 24
                };
            });
            var cacheOperation = services.BuildServiceProvider().GetRequiredService<ICacheOperation>();
            cacheOperation.RemoveAsync(CacheConstants.CurrencyList);

            return services;
        }
    }
}
