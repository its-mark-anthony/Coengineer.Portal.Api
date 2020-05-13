using Coengineer.Portal.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Project.Api
{
    public static class AuthenticationConfiguration
    {
        public static IServiceCollection ConfigureAuthentication(this IServiceCollection services)
        {
            //var environmentSettings = services.BuildServiceProvider().GetService<IEnvironmentSettingsBase>();

            //services.ConfigureBaseAuthentication(() =>
            //{
            //    return new CoreAuthenticationOptions()
            //    {
            //        JwtPublicKey = environmentSettings.JwtPublicKey,
            //        JwtValidAudience = environmentSettings.JwtValidAudience,
            //        JwtValidIssuer = environmentSettings.JwtValidIssuer
            //    };
            //});
            services.AddAuthentication();
            return services;
        }
    }
}
