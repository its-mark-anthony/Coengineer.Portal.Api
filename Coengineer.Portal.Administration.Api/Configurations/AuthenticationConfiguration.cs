using Coengineer.Portal.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Administration.Api
{
    public static class AuthenticationConfiguration
    {
        public static IServiceCollection ConfigureAuthentication(this IServiceCollection services)
        {
            var environmentSettings = services.BuildServiceProvider().GetService<IEnvironmentSettingsBase>();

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
