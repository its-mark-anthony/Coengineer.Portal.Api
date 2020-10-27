using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiApprovalPathService : ApiClientBase, IApiApprovalPathService
    {
        private readonly ILogger<ApiApproverService> _logger;

        public ApiApprovalPathService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiApproverService> logger) :
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteApprovalPaths)
        {
            _logger = logger;
        }

        /// <summary>
        /// Gets the approval paths
        /// </summary>
        /// <param name="userId">User id of the user which to obtain the approval path</param>
        /// <param name="moduleId">Module id to be obtained</param>
        public async Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathAsync(
            Guid userId, 
            Guid moduleId, 
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/users/{userId}/modules/{moduleId}";
                var apiResponse = await ApiHttpClient(requester).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError,
                        $"/approval-paths/users/{ userId }/modules/{ moduleId }"));

                return await MapApiEntityResponseAsync<ApprovalPathDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDto>(exception.Message);
            }
        }
    }
}
