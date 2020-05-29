namespace Coengineer.Portal.ApiClient
{
    public interface IHttpClientOptions
    {
        string JwtToken { get; }

        void SetJwtToken(string token);
    }
}
