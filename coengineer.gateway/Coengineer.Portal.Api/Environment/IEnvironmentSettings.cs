using Coengineer.Portal.Core;

namespace Coengineer.Portal.Api
{
    public interface IEnvironmentSettings : IEnvironmentSettingsBase
    {
        #region Microservices Urls

        string AdministrationUrl { get; }
        string EngineeringDbUrl { get; }

        #endregion
    }
}
