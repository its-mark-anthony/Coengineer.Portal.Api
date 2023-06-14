namespace Coengineer.Portal.Idp.Domain
{
    public interface IEnvironmentService
    {
        #region Database
        string DbHost { get; }

        string DbPort { get; }

        string DbName { get; }

        string DbUser { get; }

        string DbPassword { get; }

        string DbPooling { get; }
        #endregion

        #region JWT Issuance
        string JwtValidIssuer { get; }

        string JwtValidAudience { get; }

        string JwtPublicKey { get; }

        string JwtPrivateKey { get; }

        string JwtExpiryDays { get; }

        string JwtCookieName { get; }
        #endregion

        #region SMTP Settings
        string SmtpServer { get; }

        string SmtpPort { get; }

        string SmtpFrom { get; }

        string SmtpUser { get; }

        string SmtpPassword { get; }
        #endregion
    }
}
