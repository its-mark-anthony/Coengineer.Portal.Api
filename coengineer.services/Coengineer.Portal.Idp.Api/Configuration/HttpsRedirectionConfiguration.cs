using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Coengineer.Portal.Idp.Api
{
    public static class HttpsRedirectionConfiguration
    {
        public static IServiceCollection ConfigureHttpsRedirection(this IServiceCollection services)
        {
            var environment = services.BuildServiceProvider().GetService<IWebHostEnvironment>();

            if (environment.IsDevelopment()) 
            {
                services.AddHttpsRedirection(options =>
                {
                    options.RedirectStatusCode = StatusCodes.Status307TemporaryRedirect;
                    options.HttpsPort = 5001;
                });
            }
            else
            {
                services.AddHttpsRedirection(options =>
                {
                    options.RedirectStatusCode = StatusCodes.Status307TemporaryRedirect;
                    options.HttpsPort = 443;
                });
            }
            return services;
        }
    }
}
