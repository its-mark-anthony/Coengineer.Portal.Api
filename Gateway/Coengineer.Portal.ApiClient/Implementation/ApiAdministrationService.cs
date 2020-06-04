using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiAdministrationService : ApiClientBase, IApiAdministrationService
    {
        private readonly ILogger<ApiAdministrationService> _logger;

        public ApiAdministrationService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiAdministrationService> logger) :
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl)
        {
            _logger = logger;
        }

        public async Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync()
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync("/identity");

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserIdentityDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserIdentityDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserIdentityDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityByTokenAsync(string token)
        {
            try
            {
                ApiHttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(ApiConstants.HttpSchemeBearer, token);
                var apiResponse = await ApiHttpClient.GetAsync("/identity");

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserIdentityDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserIdentityDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserIdentityDto>(exception.Message);
            }
        }

    }
}
