using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiJobService : ApiClientBase, IApiJobService
    {
        public ApiJobService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiJobService> logger) :
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteJobs, mapper, logger)
        {
        }

        public async Task<Response<List<JobDto>>> SearchJobsAsync(
            JobsCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<JobsCriteria>(criteria);
                var apiEndPoint = $"/{ ApiRoute }/search";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndPoint,
                    SerializeRequestPayload(apiCriteria));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<JobDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<JobDto>(exception.Message);
            }
        }

        public async Task<Response<JobConnectionDto>> GetConnectionAsync()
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
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<JobConnectionDto>(exception.Message);
            }
        }
    }
}
