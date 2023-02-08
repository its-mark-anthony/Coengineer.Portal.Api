using Coengineer.Portal.Core;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Coengineer.Portal.Administration.Api
{
    public static class CacheConfiguration
    {
        public static IServiceCollection ConfigureCache(this IServiceCollection services)
        {
            var environment = services
                .BuildServiceProvider()
                .GetRequiredService<IEnvironmentSettingsBase>();

            services.ConfigureCoreCache(() =>
            {
                return new CoreCacheOptions()
                {
                    Host = environment.RedisHost,
                    Port = Convert.ToUInt16(environment.RedisPort),
                    User = environment.RedisUser,
                    Password = environment.RedisPassword,
                    MaxStoreTimeInHour = 24
                };
            });

            return services;
        }
    }
}
