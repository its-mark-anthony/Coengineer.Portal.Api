using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Coengineer.Portal.Administration.Api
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
                    .ConfigureLogging()
                    .ConfigureAutoMapper()
                    .ConfigureCorsPolicy()
                    .ConfigureAuthentication()
                    .ConfigureDatabase()
                    .ConfigureResponseCompression()
                    .ConfigureCoreServices<IEntityServiceBase>("Coengineer.Portal.Administration.Domain")
                    //.ConfigureHangfire()
                    .ConfigureStorage()
                    .ConfigureFeatureManagement()
                    .ConfigureEventBus()
                    .ConfigureEventHandlers()
                    .ConfigureEventSubscribers()
                    .ConfigureCache();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            app.UseCors(ApiConstants.UserCorsPolicyName);
            app.UseRouting();

            // Use the authentication
            var environmentSettings = app.ApplicationServices.GetService<IEnvironmentSettingsBase>();
            app.UseCoreAuthentication(environmentSettings.JwtCookieName);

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
