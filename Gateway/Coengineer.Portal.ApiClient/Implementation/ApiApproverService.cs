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
    public class ApiApproverService : ApiClientBase, IApiApproverService
    {
        private readonly ILogger<ApiApproverService> _logger;

        public ApiApproverService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiApproverService> logger) :
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl, ApiConstants.ApiRouteApprovers)
        {
            _logger = logger;
        }

        /// <summary>
        /// Gets the approver path summary
        /// </summary>
        /// <param name="moduleId">Module id</param>
        public async Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetApproverPathSummary(Guid moduleId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/path-summary/{moduleId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ApprovalPathSummaryDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ApprovalPathSummaryDto>(exception.Message);
            }
        }
    }
}
