using Coengineer.Portal.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Api
{
    public static class AuthenticationConfiguration
    {
        public static IServiceCollection ConfigureAuthentication(this IServiceCollection services)
        {
            var environmentSettings = services.BuildServiceProvider().GetService<IEnvironmentSettings>();

            services.ConfigureCoreAuthentication(() =>
            {
                return new CoreAuthenticationOptions()
                {
                    JwtPublicKey = environmentSettings.JwtPublicKey,
                    JwtValidAudience = environmentSettings.JwtValidAudience,
                    JwtValidIssuer = environmentSettings.JwtValidIssuer,
                    JwtCookieName = environmentSettings.JwtCookieName
                };
            });
            return services;
        }
    }
}
