using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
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

            return services;
        }
    }
}
