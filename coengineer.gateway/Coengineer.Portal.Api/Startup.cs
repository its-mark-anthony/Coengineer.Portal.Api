using System;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.BackgroundJob;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Coengineer.Portal.Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.ConfigureEnvironment()
                    .ConfigureControllers()
                    .ConfigureFluentValidation()
                    .ConfigureLogging()
                    .ConfigureAutoMapper()
                    .ConfigureCorsPolicy()
                    .ConfigureAuthentication()
                    .ConfigureResponseCompression()
                    .ConfigureApiClient()
                    .ConfigureEventBus()
                    .ConfigureEventHandlers()
                    .ConfigureEventSubscribers()
                    .ConfigureBackgroundJob()
                    .ConfigureSwaggerDocumentation()
                    .ConfigureDocument();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            // Use swagger documentation
            app.UseSwagger(action => action.RouteTemplate = "docs/{documentName}/swagger.json");
            app.UseSwaggerUI(action =>
            {
                action.RoutePrefix = "docs";
                action.SwaggerEndpoint($"/docs/{ApiConstants.DocumentVersion}/swagger.json", ApiConstants.DocumentVersion);
            });

            app.UseBackgroundJobs();
            app.UseRouting();
            app.UseCors(ApiConstants.CoengineerPolicyName);

            // Use the authentication
            var environmentSettings = app.ApplicationServices.GetService<IEnvironmentSettings>();
            app.UseCoreAuthentication(environmentSettings.JwtCookieName);

            // Use the middleware to pass the token on the API client
            var httpClientOptions = app.ApplicationServices.GetService<IHttpClientOptions>();
            app.UseMiddleware<ApiClientMiddleware>(httpClientOptions);

            // Use Router configuration
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller}/{action}/{id?}",
                    defaults: new { controller = "Home", action = "Index" });
            });
        }
    }
}
