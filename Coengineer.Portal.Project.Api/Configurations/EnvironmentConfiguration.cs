using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Project.Api
{
    public static class EnvironmentConfiguration
    {
        public static IServiceCollection ConfigureEnvironment(this IServiceCollection services)
        {
            services.AddSingleton<IProjectEnvironment, ProjectEnvironment>();
            return services;
        }
    }
}
