using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiModuleService : ApiClientBase, IApiModuleService
    {
        private readonly ILogger<ApiModuleService> _logger;

        public ApiModuleService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiModuleService> logger) :
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteModules)
        {
            _logger = logger;
        }

        public async Task<ServiceEntityResponse<ModuleDto>> GetModuleByCodeAsync(ModuleCode code)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{(int)code}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<ModuleDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<ModuleDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ModuleDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<ModuleDto>> GetAllModulesAsync()
        {
            try
            {
                // TODO(jesigua): modules/all? we dont use all for endpoints. use standard endpoints.
                var apiResponse = await ApiHttpClient().GetAsync($"/modules/all");

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<ModuleDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<ModuleDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ModuleDto>(exception.Message);
            }
        }
    }
}
