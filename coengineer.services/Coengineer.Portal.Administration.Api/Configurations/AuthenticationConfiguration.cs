using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Administration.Api
{
    public static class AuthenticationConfiguration
    {
        public static IServiceCollection ConfigureAuthentication(this IServiceCollection services, IMicroserviceSecrets secretsConfig)
        {
            services.ConfigureCoreAuthentication(() =>
            {
                return new CoreAuthenticationOptions()
                {
                    JwtPublicKey = secretsConfig.JwtPublicKey,
                    JwtValidAudience = secretsConfig.JwtValidAudience,
                    JwtValidIssuer = secretsConfig.JwtValidIssuer,
                    JwtCookieName = secretsConfig.JwtCookieName
                };
            });
            return services;
        }
    }
}
