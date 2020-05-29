using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace Coengineer.Portal.Administration.Api
{
    public static class SwaggerConfiguration
    {
        public static IServiceCollection ConfigureSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "eShopOnContainers - Basket HTTP API",
                    Version = "v1",
                    Description = "The Basket Service HTTP API"
                });
                options.DescribeAllParametersInCamelCase();
            });

            return services;
        }
    }
}
