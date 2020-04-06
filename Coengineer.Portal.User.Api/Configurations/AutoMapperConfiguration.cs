using AutoMapper;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.User.Api
{
    public static class AutoMapperConfiguration
    {
        public static IServiceCollection ConfigureAutoMapper(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(Startup));
            return services;
        }
    }
}
