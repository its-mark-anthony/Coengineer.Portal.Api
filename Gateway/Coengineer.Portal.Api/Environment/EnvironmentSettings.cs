using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Api
{
    public class EnvironmentSettings : EnvironmentSettingsBase, IEnvironmentSettings
    {
        public string TimesheetUrl => GetEnvVariable(EnvironmentConstants.ServiceTimesheetUrl);

        public string ProjectUrl => GetEnvVariable(EnvironmentConstants.ServiceProjectUrl);

        public string AdministrationUrl => GetEnvVariable(EnvironmentConstants.ServiceAdministrationUrl);

        public string AccountingUrl => GetEnvVariable(EnvironmentConstants.ServiceAccountingUrl);
    }
}
