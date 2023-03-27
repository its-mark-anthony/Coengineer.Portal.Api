using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public class ApiInformationService : ApiClientBase, IApiInformationService
    {

        public ApiInformationService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig)
            : base(apiConfig.AdministrationUrl,
                  ApiConstants.ApiRouteInformations,
                  httpClient, 
                  serviceProvider)
        {
        }

        public async Task<Response<UserStatusDto>> GetUserStatusAsync()
        {
            var apiEndpoint = $"/{ApiRoute}/user-status";
            var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
            if (!apiResponse.IsSuccessStatusCode)
                MapApiErrorEntityResponse<UserStatusDto>(apiResponse.ReasonPhrase);

            return await MapApiEntityResponseAsync<UserStatusDto>(apiResponse.Content);
        }
    }
}
