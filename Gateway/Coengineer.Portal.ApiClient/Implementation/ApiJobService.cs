using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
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

        public async Task<ServiceEntityResponse<JobConnectionDto>> GetConnectionAsync()
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/connection";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<JobConnectionDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<JobConnectionDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<JobConnectionDto>(exception.Message);
            }
        }
    }
}
