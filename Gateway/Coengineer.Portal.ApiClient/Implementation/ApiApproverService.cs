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
    public class ApiApproverService : ApiClientFactoryBase<
        ApproverDto,
        ApproverDto,
        ApproverCreateDto,
        ApproverUpdateDto,
        ApproversCriteria>, IApiApproverService
    {
        private readonly ILogger<ApiApproverService> _logger;

        public ApiApproverService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiApproverService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteApprovers)
        {
            _logger = logger;
        }

        public async Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetApproverPathSummaryAsync(Guid moduleId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/path-summary/{moduleId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndPoint);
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

        public async Task<ServiceEntityResponse<ApproverDto>> GetApproverAsync(Guid userId)
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/users/{ userId }";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiEntityResponseAsync<ApproverDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApproverDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<UserDto>> GetAvailableUsersAsync()
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/available-users";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<UserDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<UserDto>(exception.Message);
            }
        }
    }
}
