namespace Coengineer.Portal.Approver.Api
{
    public interface IEnvironmentSettings
    {
        #region Database
        string DbHost { get; }

        string DbPort { get; }

        string DbName { get; }

        string DbUser { get; }

        string DbPassword { get; }

        string DbPooling { get; }
        #endregion

        void LogSettings();
    }
}
