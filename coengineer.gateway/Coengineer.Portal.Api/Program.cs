using Coengineer.Portal.Api;
using Coengineer.Portal.ApiClient;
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
builder.Services.ConfigureFluentValidation();
builder.Services.ConfigureLogging();
builder.Services.ConfigureAutoMapper();
builder.Services.ConfigureCorsPolicy();
builder.Services.ConfigureAuthentication(secretsConfig);
builder.Services.ConfigureResponseCompression();
builder.Services.ConfigureApiClient(secretsConfig);
builder.Services.ConfigureEventBus(secretsConfig);
builder.Services.ConfigureEventHandlers();
builder.Services.ConfigureEventSubscribers();
builder.Services.ConfigureBackgroundJob(secretsConfig);
builder.Services.ConfigureSwaggerDocumentation();
builder.Services.ConfigureDocument();

// Setup application builder
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseSwagger(action => action.RouteTemplate = "docs/{documentName}/swagger.json");
app.UseSwaggerUI(action =>
{
    action.RoutePrefix = "docs";
    action.SwaggerEndpoint($"/docs/{ApiConstants.DocumentVersion}/swagger.json", ApiConstants.DocumentVersion);
});

app.UseBackgroundJobs();
app.UseRouting();
app.UseCors(ApiConstants.CoengineerPolicyName);
app.UseCoreAuthentication(secretsConfig.JwtCookieName);

var httpClientOptions = app.Services.GetService<IHttpClientOptions>();
app.UseMiddleware<ApiClientMiddleware>(httpClientOptions);

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller}/{action}/{id?}",
        defaults: new { controller = "Home", action = "Index" });
});

app.Run();
