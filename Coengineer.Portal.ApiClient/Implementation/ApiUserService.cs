using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiUserService : ApiClientBase, IApiUserService
    {
        private readonly ILogger<ApiUserService> _logger;

        public ApiUserService(
            HttpClient httpClient,
            IApiClientConfig apiConfig,
            ILogger<ApiUserService> logger) :
          base(httpClient, apiConfig.UserUrl)
        {
            _logger = logger;
        }

        public async Task<ServiceEntityResponse<UserIdentityDto>> GetUserIdentityAsync()
        {
            try
            {
                var apiResponse = await ApiHttpClient.GetAsync("/identity");
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "users"));
                }
                return await MapApiEntityResponseAsync<UserIdentityDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<UserIdentityDto>(exception.Message);
            }
        }

    }
}
