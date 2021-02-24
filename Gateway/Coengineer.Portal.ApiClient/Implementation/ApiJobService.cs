using System.Net.Http;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiJobService : ApiClientFactoryBase<
        JobDto,
        JobDto,
        JobSaveDto,
        JobSaveDto,
        JobsCriteria>, IApiJobService
    {
        public ApiJobService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiJobService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteJobs)
        {
        }
    }
}
