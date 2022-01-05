using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiIdentityService : ApiClientBase, IApiIdentityService
    {
        public ApiIdentityService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) 
            : base(apiConfig.AdministrationUrl, 
                  ApiConstants.ApiRouteIdentity,
                  httpClient,
                  serviceProvider)
        {
        }

        /// <summary>
        /// Gets currently logged in user identity
        /// </summary>
        public async Task<Response<UserIdentityDto>> GetUserIdentityAsync()
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<UserIdentityDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<UserIdentityDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserIdentityDto>(exception.Message);
            }
        }
    }
}
