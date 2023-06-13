using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using System;

namespace Coengineer.Portal.Core.Config
{
    public static class SecretsManagerConfig
    {
        public static WebApplicationBuilder AddSecretsManager<TProgram>(this WebApplicationBuilder builder)
            where TProgram : class
        {
            var environmentMode = builder.Environment.EnvironmentName.ToLower();
            if (environmentMode != "localhost")
            {
                var environmentConfig = new EnvironmentConfig();
                var credential = new ClientSecretCredential(environmentConfig.AzureTenantId, environmentConfig.AzureClientId, environmentConfig.AzureClientSecret);
                var clientSecret = new SecretClient(new Uri(environmentConfig.AzureKeyVaultUrl), credential);

                builder.Configuration.AddAzureKeyVault(clientSecret, new AzureKeyVaultConfigurationOptions());
            }
            else
            {
                builder.Configuration.AddUserSecrets<TProgram>();
            }
            return builder;
        }
    }
}
