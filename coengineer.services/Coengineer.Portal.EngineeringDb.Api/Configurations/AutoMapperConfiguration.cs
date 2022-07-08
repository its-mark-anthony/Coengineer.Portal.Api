using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.EngineeringDb.Api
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
