using System;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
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
          base(httpClient, httpClientOptions, apiConfig.AdministrationUrl)
        {
            _logger = logger;
        }

        public async Task<ServiceEntityResponse<ApprovalPathDto>> GetApprovalPathAsync(Guid userId, Guid moduleId)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync($"/approval-paths/users/{ userId }/modules/{ moduleId }");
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

        public async Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetApproverPathSummary(Guid moduleId)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync($"/approvers/path-summary/{ moduleId }");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, $"/approvers/path-summary/{ moduleId }"));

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
