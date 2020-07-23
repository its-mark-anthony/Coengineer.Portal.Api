using System.Net.Http;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiClientBase
    {
        HttpClient ApiHttpClient(ApiRequester requester = ApiRequester.Secured);
    }
}
