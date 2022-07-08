using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Api
{
    public class EnvironmentSettings : EnvironmentSettingsBase, IEnvironmentSettings
    {
        public string AdministrationUrl => GetEnvVariable(EnvironmentConstants.ServiceAdministrationUrl);
        public string EngineeringDbUrl => GetEnvVariable(EnvironmentConstants.ServiceEngineeringDbUrl);
    }
}
