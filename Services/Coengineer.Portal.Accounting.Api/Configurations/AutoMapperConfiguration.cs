using AutoMapper;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Accounting.Api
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
