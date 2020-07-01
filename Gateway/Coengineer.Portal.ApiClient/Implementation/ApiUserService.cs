using System.Net.Http;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiUserService : ApiClientFactoryBase<
        UserDto,
        UserDto,
        UserCreateDto,
        UserUpdateDto>, IApiUserService
    {
        public ApiUserService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiUserService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteUsers)
        {
        }
    }
}
