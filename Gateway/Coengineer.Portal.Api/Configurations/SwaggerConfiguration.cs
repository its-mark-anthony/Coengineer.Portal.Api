using System;
using System.IO;
using System.Reflection;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace Coengineer.Portal.Api
{
    public static class SwaggerConfiguration
    {
        public static IServiceCollection ConfigureSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc(ApiConstants.DocumentVersion, new OpenApiInfo
                {
                    Version = ApiConstants.DocumentVersion,
                    Title = ApiConstants.DocumentTitle,
                    Description = ApiConstants.DocumentDescription
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath);
                }
            });

            return services;
        }
    }
}
