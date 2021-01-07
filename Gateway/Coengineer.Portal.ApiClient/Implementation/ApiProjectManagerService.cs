using System.Net.Http;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiProjectManagerService
        : ApiClientFactoryBase<ProjectManagerDto,
            ProjectManagerDetailsDto,
            ProjectManagerCreateDto,
            ProjectManagerUpdateDto,
            ProjectManagersCriteria>, IApiProjectManagerService
    {
        public ApiProjectManagerService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiProjectManagerService> logger) :
                base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteProjectManagers)
        {
        }
    }
}
