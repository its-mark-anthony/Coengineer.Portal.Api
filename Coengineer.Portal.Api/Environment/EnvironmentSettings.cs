using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Api
{
    public class EnvironmentSettings : IEnvironmentSettings
    {
        public string TimesheetUrl => GetEnvVariable(EnvironmentConstants.ServiceTimesheetUrl);

        public string ProjectUrl => GetEnvVariable(EnvironmentConstants.ServiceProjectUrl);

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
    }
}
