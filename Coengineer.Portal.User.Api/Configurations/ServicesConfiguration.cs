using Coengineer.Portal.User.Service;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.User.Api
{
    public static class ServicesConfiguration
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();

            return services;
        }
    }
}
