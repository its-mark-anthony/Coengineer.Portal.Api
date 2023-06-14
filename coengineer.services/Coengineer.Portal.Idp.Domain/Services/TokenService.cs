namespace Coengineer.Portal.Idp.Domain
{
    public class TokenService : ITokenService
    {
        public string JwtValidIssuer { get; set; }

        public string JwtValidAudience { get; set; }

        public string JwtPublicKey { get; set; }

        public string JwtPrivateKey { get; set; }

        public string JwtExpiryDays { get; set; }
    }
}
