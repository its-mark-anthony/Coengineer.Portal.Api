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
    public class ApiProjectManagerService : ApiClientBase, IApiProjectManagerService
    {
        public ApiProjectManagerService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiProjectManagerService> logger) :
                base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteProjectManagers, mapper, logger)
        {
        }

        public async Task<Response<ProjectManagerDetailsDto>> GetProjectManagerAsync(
            Guid id,
            ApiRequester requester)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient(requester).GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<ProjectManagerDetailsDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<ProjectManagerDetailsDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectManagerDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectManagerDto>>> SearchProjectManagersAsync(
            ProjectManagersCriteria criteria,
            ApiRequester requester)
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/search";
                var apiResponse = await ApiHttpClient(requester).PostAsync(apiEndPoint,
                    SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ProjectManagerDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ProjectManagerDto>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectManagerDto>>> SearchProjectManagersAsync(
            ProjectManagersCriteriaDto criteria,
            ApiRequester requester)
        {
            var apiCriteria = Mapper.Map<ProjectManagersCriteria>(criteria);
            return await SearchProjectManagersAsync(apiCriteria, requester);
        }
    }
}
