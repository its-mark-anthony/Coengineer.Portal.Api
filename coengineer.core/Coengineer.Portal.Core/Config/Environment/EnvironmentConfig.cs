using System;

namespace Coengineer.Portal.Core.Config
{
    public class EnvironmentConst
    {
        public const string Environment = "ASPNETCORE_ENVIRONMENT";
        public const string AzureKeyVaultUrl = "AZURE_KEY_VAULT_URL";
        public const string AzureTenantId = "AZURE_TENANT_ID";
        public const string AzureClientId = "AZURE_CLIENT_ID";
        public const string AzureClientSecret = "AZURE_CLIENT_SECRET";
    }

    public class EnvironmentConfig
    {
        public string EnvironmentMode => GetEnvVariable(EnvironmentConst.Environment);

        public string AzureKeyVaultUrl => GetEnvVariable(EnvironmentConst.AzureKeyVaultUrl);

        public string AzureTenantId => GetEnvVariable(EnvironmentConst.AzureTenantId);

        public string AzureClientId => GetEnvVariable(EnvironmentConst.AzureClientId);

        public string AzureClientSecret => GetEnvVariable(EnvironmentConst.AzureClientSecret);

        protected static string GetEnvVariable(string environmentKey)
        {
            try
            {
                var environmentValue = Environment.GetEnvironmentVariable(environmentKey).Trim();
                return environmentValue;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
