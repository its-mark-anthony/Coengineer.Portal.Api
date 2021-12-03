using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Api
{
    public class EnvironmentSettings : IEnvironmentSettings
    {
        public string TimesheetUrl => GetEnvVariable(EnvironmentConstants.ServiceTimesheetUrl);

        public string ProjectUrl => GetEnvVariable(EnvironmentConstants.ServiceProjectUrl);

        public string AdministrationUrl => GetEnvVariable(EnvironmentConstants.ServiceAdministrationUrl);

        public string JwtValidIssuer => GetEnvVariable(EnvironmentConstants.JwtValidIssuer);

        public string JwtValidAudience => GetEnvVariable(EnvironmentConstants.JwtValidAudience);

        public string JwtPublicKey => GetEnvVariable(EnvironmentConstants.JwtPublicKey);

        public string JwtPrivateKey => GetEnvVariable(EnvironmentConstants.JwtPrivateKey);

        public string JwtExpiryDays => GetEnvVariable(EnvironmentConstants.JwtExpiryDays);

        public string JwtCookieName => GetEnvVariable(EnvironmentConstants.JwtCookieName);

        public string DbHost => GetEnvVariable(EnvironmentConstants.DbHost);

        public string DbPort => GetEnvVariable(EnvironmentConstants.DbPort);

        public string DbName => GetEnvVariable(EnvironmentConstants.DbName);

        public string DbHangfire => GetEnvVariable(EnvironmentConstants.DbHangfire);

        public string DbUser => GetEnvVariable(EnvironmentConstants.DbUser);

        public string DbPassword => GetEnvVariable(EnvironmentConstants.DbPassword);

        public string DbPooling => GetEnvVariable(EnvironmentConstants.DbPooling);

        protected string GetEnvVariable(string environmentKey)
        {
            try
            {
                return Environment.GetEnvironmentVariable(environmentKey).Trim();
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
