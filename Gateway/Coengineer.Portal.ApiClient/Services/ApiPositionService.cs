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
    public class ApiPositionService : ApiClientBase, IApiPositionService
    {
        public ApiPositionService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiPositionService> logger) :
                base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRoutePositions, mapper, logger)
        {
        }

        public async Task<Response<List<PositionDto>>> GetAllPositionsAsync(
            PositionsCriteriaDto criteria,
            ApiRequester requester)
        {
            try
            {
                var apiCriteria = Mapper.Map<PositionsCriteria>(criteria);
                var apiEndPoint = $"/{ ApiRoute }{ apiCriteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient(requester).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<PositionDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<PositionDto>(exception.Message);
            }
        }
    }
}
