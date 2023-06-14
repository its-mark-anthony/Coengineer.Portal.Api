namespace Coengineer.Portal.Idp.Domain
{
    public interface ITokenService
    {
        string JwtValidIssuer { get; }

        string JwtValidAudience { get; }

        string JwtPublicKey { get; }

        string JwtPrivateKey { get; }

        string JwtExpiryDays { get; }
    }
}
