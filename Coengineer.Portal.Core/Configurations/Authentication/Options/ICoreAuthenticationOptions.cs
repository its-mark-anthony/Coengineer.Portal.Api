namespace Coengineer.Portal.Core
{
    public interface ICoreAuthenticationOptions
    {
        string JwtPublicKey { get; set; }

        string JwtValidIssuer { get; set; }

        string JwtValidAudience { get; set; }

        string JwtCookieName { get; set; }
    }
}
