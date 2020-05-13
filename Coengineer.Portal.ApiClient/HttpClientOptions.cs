namespace Coengineer.Portal.ApiClient
{
    public class HttpClientOptions : IHttpClientOptions
    {
        public string JwtToken { get; set; }

        public void SetJwtToken(string token)
        {
            JwtToken = token;
        }
    }
}
