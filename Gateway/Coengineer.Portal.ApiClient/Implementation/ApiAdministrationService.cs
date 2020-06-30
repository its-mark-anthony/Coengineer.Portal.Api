using System;
using System.Net.Http;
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
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteIdentity)
        {
            _logger = logger;
        }

        public async Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync()
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync("/identity");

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

        public async Task<ServiceEntityResponse<UserDto>> GetUserByIdAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync($"/users/{ id }");

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserDto>(exception.Message);
            }
        }
    }
}
