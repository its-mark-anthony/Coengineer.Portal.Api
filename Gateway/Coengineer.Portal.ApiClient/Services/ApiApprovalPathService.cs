using System;
using System.Collections.Generic;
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
        public ApiApprovalPathService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) :
          base(apiConfig.AdministrationUrl, 
              ApiConstants.ApiRouteApprovalPaths, 
              httpClient,
              serviceProvider)
        {
        }

        public async Task<Response<ApprovalPathDetailsDto>> CreateApprovalPathAsync(ApprovalPathCreateDto payload)
        {
            return await CreateEntityAsync<ApprovalPathDetailsDto, ApprovalPathCreateDto>(payload);
        }

        public async Task<Response<ApprovalPathDetailsDto>> UpdateApprovalPathAsync(Guid id, ApprovalPathUpdateDto payload)
        {
            return await UpdateEntityAsync<ApprovalPathDetailsDto, ApprovalPathUpdateDto>(id, payload);
        }

        public async Task<Response<ApprovalPathDetailsDto>> DeleteApprovalPathAsync(Guid id)
        {
            return await DeleteEntityAsync<ApprovalPathDetailsDto>(id);
        }

        public async Task<Response<List<ApprovalPathDto>>> GetAllApprovalPathsAsync(ApprovalPathsCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<ApprovalPathsCriteria>(criteria);
                var apiEndpoint = $"/{ApiRoute}{ apiCriteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<ApprovalPathDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<ApprovalPathDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ApprovalPathDto>(exception.Message);
            }
        }

        public async Task<Response<ApprovalPathDetailsDto>> GetApprovalPathByCodeAsync(EntityType moduleCode)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/details?moduleCode={moduleCode}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<ApprovalPathDetailsDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<ApprovalPathDetailsDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<ApprovalPathDetailsDto>> GetApprovalPathAsync(Guid id)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<ApprovalPathDetailsDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<ApprovalPathDetailsDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<List<ApprovalPathItemDto>>> GetAllApprovalPathItemsAsync(
            Guid approvalPathId,
            ApprovalPathItemsCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<ApprovalPathItemsCriteria>(criteria);
                var apiEndpoint = $"/{ApiRoute}/{approvalPathId}/items{ apiCriteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<ApprovalPathItemDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<ApprovalPathItemDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ApprovalPathItemDto>(exception.Message);
            }
        }

        public async Task<Response<ApprovalPathItemDto>> CreateApprovalPathItemAsync(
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
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathItemDto>(exception.Message);
            }
        }

        public async Task<Response<ApprovalPathItemDto>> UpdateApprovalPathItemAsync(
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
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathItemDto>(exception.Message);
            }
        }

        public async Task<Response<ApprovalPathItemDto>> DeleteApprovalPathItemAsync(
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
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathItemDto>(exception.Message);
            }
        }

        public async Task<Response<ApprovalPathDetailsDto>> CloneAsync(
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
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<List<EntityModuleApprovalPathDto>>> GetEntityApprovalPathsAsync(
            EntityModuleApprovalPathsCriteria criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/entity-approval-paths{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<EntityModuleApprovalPathDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<EntityModuleApprovalPathDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<EntityModuleApprovalPathDto>(exception.Message);
            }
        }

        public async Task<Response<EntityModuleApprovalPathDto>> CreateEntityApprovalPathAsync(
            Guid entityId,
            EntityModuleApprovalPathCreateDto createPayload)
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/entity-approval-paths";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(apiEndPoint, SerializeRequestPayload(createPayload));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<EntityModuleApprovalPathDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<EntityModuleApprovalPathDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<EntityModuleApprovalPathDto>(exception.Message);
            }
        }

        public async Task<Response<EntityModuleApprovalPathDto>> UpdateEntityApprovalPathAsync(
            Guid id,
            EntityModuleApprovalPathUpdateDto updatePayload)
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/entity-approval-paths/{id}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(apiEndPoint, SerializeRequestPayload(updatePayload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<EntityModuleApprovalPathDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<EntityModuleApprovalPathDto>(exception.Message);
            }
        }

        public async Task<Response<EntityModuleApprovalPathDto>> DeleteEntityApprovalPathAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ ApiRoute }/entity-approval-paths/{id}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .DeleteAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<EntityModuleApprovalPathDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<EntityModuleApprovalPathDto>(exception.Message);
            }
        }
    }
}
