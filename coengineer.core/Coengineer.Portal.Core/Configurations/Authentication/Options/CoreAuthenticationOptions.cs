namespace Coengineer.Portal.Core
{
    public class CoreAuthenticationOptions : ICoreAuthenticationOptions
    {
        public string JwtPublicKey { get; set; }

        public string JwtValidIssuer { get; set; }

        public string JwtValidAudience { get; set; }

        public string JwtCookieName { get; set; }
    }
}
