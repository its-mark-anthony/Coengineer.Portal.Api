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
                return Environment.GetEnvironmentVariable(environmentKey);
            }
            catch
            {
                return string.Empty;
            }
        }

        public void LogSettings()
        {
            Console.WriteLine("Environment Settings\n");
            Console.WriteLine("==================================================");

            PropertyInfo[] properties = typeof(EnvironmentSettings).GetProperties();

            foreach (PropertyInfo property in properties)
            {
                var name = property.Name;
                if (name != "Item")
                {
                    var value = property.GetValue(this);

                    Console.WriteLine($"{name}: {value}\n");
                }
            }

            Console.WriteLine("==================================================\n");
        }
    }
}
