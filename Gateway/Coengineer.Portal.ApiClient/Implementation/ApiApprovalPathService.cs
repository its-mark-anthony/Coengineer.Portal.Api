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
    public class ApiApprovalPathService : ApiClientFactoryBase<
        ApprovalPathDto,
        ApprovalPathDetailsDto,
        ApprovalPathCreateDto,
        ApprovalPathUpdateDto,
        ApprovalPathsCriteria>, IApiApprovalPathService
    {
        public ApiApprovalPathService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiApprovalPathService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.AdministrationUrl, ApiConstants.ApiRouteApprovalPaths)
        {
        }

        public async Task<ServiceCollectionResponse<ApprovalPathItemDto>> SearchApprovalPathItemsAsync(
            Guid approvalPathId,
            ApprovalPathItemsCriteria criteria,
            Paging paging)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{approvalPathId}/items/search";
                var apiResponse = await ApiHttpClient().PostAsync(paging.ToParameterString(apiEndpoint),
                    SerializeRequestPayload(criteria));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<ApprovalPathItemDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<ApprovalPathItemDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ApprovalPathItemDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathItemDto>> CreateApprovalPathItemAsync(
            Guid approvalPathId, 
            ApprovalPathItemCreateDto payload)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{approvalPathId}/items";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, SerializeRequestPayload(payload));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<ApprovalPathItemDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<ApprovalPathItemDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathItemDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathItemDto>> UpdateApprovalPathItemAsync(
            Guid id,
            Guid itemId,
            ApprovalPathItemUpdateDto payload)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/items/{itemId}";
                var apiResponse = await ApiHttpClient().PutAsync(apiEndpoint, SerializeRequestPayload(payload));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<ApprovalPathItemDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<ApprovalPathItemDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathItemDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathItemDto>> DeleteApprovalPathItemAsync(
            Guid approvalPathId, 
            Guid approvalPathItemId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{approvalPathId}/items/{approvalPathItemId}";
                var apiResponse = await ApiHttpClient().DeleteAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<ApprovalPathItemDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<ApprovalPathItemDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathItemDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<ApprovalPathSummaryDto>> GetPathSummaryByModuleAsync(
            Guid moduleId)
        {
            try
            {
                // approval-path/summary/{moduleId}
                var apiEndPoint = $"/{ ApiRoute }/summary/{moduleId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<ApprovalPathSummaryDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ApprovalPathSummaryDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetUserApprovalPathAsync(
            Guid userId,
            Guid moduleId)
        {
            try
            {
                // approval-path/summary/{moduleId}
                var apiEndPoint = $"/{ ApiRoute }/users/{userId}/modules/{moduleId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiEntityResponseAsync<ApprovalPathDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> CloneAsync(
            Guid id,
            ApprovalPathCloneDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/{ id }/clone";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.CloneEntityError, id, "ApprovalPath"));
                }

                return await MapApiEntityResponseAsync<ApprovalPathDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDetailsDto>(exception.Message);
            }
        }
    }
}
