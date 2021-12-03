namespace Coengineer.Portal.Api
{
    public interface IEnvironmentSettings
    {
        #region Microservices Urls

        string TimesheetUrl { get; }

        string ProjectUrl { get; }

        string AdministrationUrl { get; }

        #endregion

        #region Authentication

        string JwtValidIssuer { get; }

        string JwtValidAudience { get; }

        string JwtPublicKey { get; }

        string JwtPrivateKey { get; }

        string JwtExpiryDays { get; }

        string JwtCookieName { get; }
        #endregion

        #region Database
        string DbHost { get; }

        string DbPort { get; }

        string DbName { get; }

        string DbHangfire { get; }

        string DbUser { get; }

        string DbPassword { get; }

        string DbPooling { get; }
        #endregion
    }
}
