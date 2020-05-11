using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Timeoff.Api
{
    public static class AuthenticationConfiguration
    {
        public static IServiceCollection ConfigureAuthentication(this IServiceCollection services)
        {
            services.AddAuthentication();
            return services;
        }
    }
}
