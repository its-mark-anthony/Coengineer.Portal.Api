using Coengineer.Portal.Timesheet.DataLayer;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Timesheet.Api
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
