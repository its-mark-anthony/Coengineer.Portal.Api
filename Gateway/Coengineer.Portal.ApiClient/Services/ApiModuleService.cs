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
    public class ApiModuleService : ApiClientBase, IApiModuleService
    {
        public ApiModuleService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiModuleService> logger) :
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteModules, mapper, logger)
        {
        }

        public async Task<Response<List<ModuleDto>>> SearchModulesAsync(
            ModulesCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<ModulesCriteria>(criteria);
                var apiEndPoint = $"/{ ApiRoute }/search";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndPoint,
                    SerializeRequestPayload(apiCriteria));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ModuleDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ModuleDto>(exception.Message);
            }
        }
    }
}
