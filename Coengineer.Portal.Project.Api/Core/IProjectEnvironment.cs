using Coengineer.Portal.Core;

namespace Coengineer.Portal.Project.Api
{
    public interface IProjectEnvironment : IEnvironmentSettingsBase
    {
        void LogSettings();
    }
}
