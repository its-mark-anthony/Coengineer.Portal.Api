using Coengineer.Portal.Project.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Coengineer.Portal.Project.Api
{
    public static class ServicesConfiguration
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<ITaskService, TaskService>();
            services.AddScoped<IProjectManagerService, ProjectManagerService>();

            return services;
        }
    }
}
