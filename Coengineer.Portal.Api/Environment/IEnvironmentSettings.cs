namespace Coengineer.Portal.Api
{
    public interface IEnvironmentSettings
    {
        #region Microservices Urls
        string TimesheetUrl { get; }

        string ProjectUrl { get; }
        #endregion
    }
}
