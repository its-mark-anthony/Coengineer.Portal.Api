using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class ApiUserProfileService : ApiClientBase, IApiUserProfileService
    {

        public ApiUserProfileService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig)
            : base(apiConfig.AdministrationUrl,
                  ApiConstants.ApiRouteProfiles,
                  httpClient, 
                  serviceProvider)
        {
        }

        public async Task<Response<UserDetailsDto>> GetUserProfileAsync()
        {
            var apiUserEndpoint = $"/{ApiRoute}";
            var apiResponse = await ApiHttpClient().GetAsync(apiUserEndpoint);
            if (!apiResponse.IsSuccessStatusCode)
                MapApiErrorEntityResponse<UserDetailsDto>(apiResponse.ReasonPhrase);

            var userResponse = await MapApiEntityResponseAsync<UserDetailsDto>(apiResponse.Content);
            return userResponse;
        }

        public async Task<Response<IdResponseDto>> PatchUserProfileAsync(UserPatchDto payload)
        {
            return await PatchEntityAsync<IdResponseDto, UserPatchDto> (UserContext.UserId, payload);
        }
    }
}
