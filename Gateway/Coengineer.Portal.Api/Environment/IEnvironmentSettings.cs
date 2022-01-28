using Coengineer.Portal.Core;

namespace Coengineer.Portal.Api
{
    public interface IEnvironmentSettings : IEnvironmentSettingsBase
    {
        #region Microservices Urls

        string TimesheetUrl { get; }

        string ProjectUrl { get; }

        string AdministrationUrl { get; }

        string AccountingUrl { get; }

        #endregion
    }
}
