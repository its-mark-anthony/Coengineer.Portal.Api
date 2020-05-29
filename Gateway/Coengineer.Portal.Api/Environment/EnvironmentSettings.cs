using System;
using System.Reflection;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Api
{
    public class EnvironmentSettings : IEnvironmentSettings
    {
        public string TimesheetUrl => GetEnvVariable(EnvironmentConstants.ServiceTimesheetUrl);

        public string ProjectUrl => GetEnvVariable(EnvironmentConstants.ServiceProjectUrl);

        public string TimeoffUrl => GetEnvVariable(EnvironmentConstants.ServiceTimeoffUrl);

        public string AdministrationUrl => GetEnvVariable(EnvironmentConstants.ServiceAdministrationUrl);

        public string JwtValidIssuer => GetEnvVariable(EnvironmentConstants.JwtValidIssuer);

        public string JwtValidAudience => GetEnvVariable(EnvironmentConstants.JwtValidAudience);

        public string JwtPublicKey => GetEnvVariable(EnvironmentConstants.JwtPublicKey);

        public string JwtPrivateKey => GetEnvVariable(EnvironmentConstants.JwtPrivateKey);

        public string JwtExpiryDays => GetEnvVariable(EnvironmentConstants.JwtExpiryDays);

        public string JwtCookieName => GetEnvVariable(EnvironmentConstants.JwtCookieName);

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
