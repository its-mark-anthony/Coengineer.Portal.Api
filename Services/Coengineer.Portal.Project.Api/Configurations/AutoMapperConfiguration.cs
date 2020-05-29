using AutoMapper;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Project.Api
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
