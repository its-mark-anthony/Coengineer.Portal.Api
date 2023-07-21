using Coengineer.Portal.Administration.Api;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Setup environment variables initially
builder.AddSecretsManager<Program>();
var secretsConfig = builder.Configuration.GetSection("Coengineer")
    .Get<MicroserviceSecrets>(c => c.BindNonPublicProperties = true);
builder.Services.AddSingleton<IMicroserviceSecrets, MicroserviceSecrets>(service => secretsConfig);

// Setup core configurations and services.
builder.Services.ConfigureControllers();
builder.Services.ConfigureLogging();
builder.Services.ConfigureAutoMapper();
builder.Services.ConfigureCorsPolicy();
builder.Services.ConfigureAuthentication(secretsConfig);
builder.Services.ConfigureDatabase(secretsConfig);
builder.Services.ConfigureResponseCompression();
builder.Services.ConfigureCoreServices<IEntityServiceBase>("Coengineer.Portal.Administration.Domain");
builder.Services.ConfigureStorage(secretsConfig);
builder.Services.ConfigureFeatureManagement(secretsConfig);
builder.Services.ConfigureEventBus(secretsConfig);
builder.Services.ConfigureEventHandlers();
builder.Services.ConfigureEventSubscribers();
builder.Services.ConfigureCache(secretsConfig);
builder.Services.ConfigureBackgroundJobs(secretsConfig);
builder.Services.ConfigureDocument();
builder.Services.AddSingleton<IReportGenerateDirector, ReportGenerateDirector>();

// Setup application builder
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseBackgroundJobs();
app.UseCors(ApiConstants.UserCorsPolicyName);
app.UseRouting();

// Use the authentication
app.UseCoreAuthentication(secretsConfig.JwtCookieName);

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller}/{action}/{id?}",
        defaults: new { controller = "Home", action = "Index" });
});

app.Run();
