namespace Coengineer.Portal.Api
{
    public interface IEnvironmentSettings
    {
        #region Microservices Urls

        string TimesheetUrl { get; }

        string ProjectUrl { get; }

        string TimeoffUrl { get; }

        string UserUrl { get; }

        #endregion

        #region Authentication

        string JwtValidIssuer { get; }

        string JwtValidAudience { get; }

        string JwtPublicKey { get; }

        string JwtPrivateKey { get; }

        string JwtExpiryDays { get; }

        #endregion
    }
}
