using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiAdministrationService : ApiClientBase, IApiAdministrationService
    {
        private readonly ILogger<ApiAdministrationService> _logger;

        public ApiAdministrationService(
            HttpClient httpClient,
            IApiClientConfig apiConfig,
            ILogger<ApiAdministrationService> logger) :
          base(httpClient, apiConfig.AdministrationUrl)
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
