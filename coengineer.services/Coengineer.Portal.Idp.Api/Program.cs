using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Config;
using Coengineer.Portal.Idp.Api;
using Coengineer.Portal.Idp.Shared;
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
builder.Services.ConfigureLogging();
builder.Services.ConfigureControllers();
builder.Services.ConfigureAutoMapper();
builder.Services.ConfigureCorsPolicy();
builder.Services.ConfigureDatabase(secretsConfig);
builder.Services.ConfigureAuthentication(secretsConfig);
builder.Services.ConfigureResponseCompression();
builder.Services.ConfigureEntityServices(secretsConfig);
builder.Services.ConfigureMailer(secretsConfig);

// Setup application builder
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors(AuthConstants.CorsPolicyName);
app.UseRouting();

// Use the authentication
app.UseMiddleware<HttpOnlyAuthenticationMiddleware>(secretsConfig.JwtCookieName);
app.UseAuthentication();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller}/{action}/{id?}",
        defaults: new { controller = "Home", action = "Index" });
});

app.Run();
