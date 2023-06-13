using System;
using Coengineer.Portal.Idp.Shared;

namespace Coengineer.Portal.Idp.Domain
{
    public class EnvironmentService : IEnvironmentService
    {
        public string DbHost => GetEnvVariable(EnvConstants.DbHost);

        public string DbPort => GetEnvVariable(EnvConstants.DbPort);

        public string DbName => GetEnvVariable(EnvConstants.DbName);

        public string DbUser => GetEnvVariable(EnvConstants.DbUser);

        public string DbPassword => GetEnvVariable(EnvConstants.DbPassword);

        public string DbPooling => GetEnvVariable(EnvConstants.DbPooling);

        public string JwtValidIssuer => GetEnvVariable(EnvConstants.JwtValidIssuer);

        public string JwtValidAudience => GetEnvVariable(EnvConstants.JwtValidAudience);

        public string JwtPublicKey => GetEnvVariable(EnvConstants.JwtPublicKey);

        public string JwtPrivateKey => GetEnvVariable(EnvConstants.JwtPrivateKey);

        public string JwtExpiryDays => GetEnvVariable(EnvConstants.JwtExpiryDays);

        public string JwtCookieName => GetEnvVariable(EnvConstants.JwtCookieName);

        public string SmtpServer => GetEnvVariable(EnvConstants.SmtpServer);

        public string SmtpPort => GetEnvVariable(EnvConstants.SmtpPort);

        public string SmtpFrom => GetEnvVariable(EnvConstants.SmtpFrom);

        public string SmtpUser => GetEnvVariable(EnvConstants.SmtpUser);

        public string SmtpPassword => GetEnvVariable(EnvConstants.SmtpPassword);

        private string GetEnvVariable(string environmentKey)
        {
            try
            {
                return Environment.GetEnvironmentVariable(environmentKey)?.Trim();
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
