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
    public class ApiProjectClientEngagementService : ApiClientBase, IApiProjectClientEngagementService
    {
        private readonly IApiAttachmentService _apiAttachmentService;

        public ApiProjectClientEngagementService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,

            IApiAttachmentService apiAttachmentService)
            : base(apiConfig.AdministrationUrl,
                ApiConstants.ApiRouteProjects,
                httpClient,
                serviceProvider)
        {
            _apiAttachmentService = apiAttachmentService;
        }

        public async Task<Response<List<ProjectClientPurchaseOrderDto>>> GetClientPurchaseOrderAsync(
            Guid id,
            ProjectClientPurchaseOrderCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/client-purchase-order/{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<List<ProjectClientPurchaseOrderDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProjectClientPurchaseOrderDto>>(exception.Message);
            }
        }

        public async Task<Response<ProjectClientPurchaseOrderDto>> GetClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/client-purchase-order/{purchaseOrderId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError,
                        apiEndpoint, purchaseOrderId));

                return await MapApiEntityResponseAsync<ProjectClientPurchaseOrderDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectClientPurchaseOrderDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateClientPurchaseOrderAsync(
            Guid id,
            ProjectClientPurchaseOrderCreateDto createPayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/client-purchase-order";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(route, SerializeRequestPayload(createPayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, route));

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> UpdateClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            ProjectClientPurchaseOrderUpdateDto updatePayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/client-purchase-order/{purchaseOrderId}";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(route, SerializeRequestPayload(updatePayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, route));

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<bool>> DeleteClientPurchaseOrderAsync(Guid id, Guid purchaseOrderId)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/client-purchase-order/{purchaseOrderId}";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .DeleteAsync(route);
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, route));

                return await MapApiEntityResponseAsync<bool>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<bool>(exception.Message);
            }
        }

        public async Task<Response<List<ProjectClientContractDto>>> GetClientContractAsync(
            Guid id,
            ProjectClientContractCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/client-contract/{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                return await MapApiEntityResponseAsync<List<ProjectClientContractDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ProjectClientContractDto>>(exception.Message);
            }
        }

        public async Task<Response<ProjectClientContractDto>> GetClientContractAsync(
            Guid id,
            Guid contractId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/client-contract/{contractId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, apiEndpoint, contractId));

                return await MapApiEntityResponseAsync<ProjectClientContractDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ProjectClientContractDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateClientContractAsync(
            Guid id,
            ProjectClientContractCreateDto createPayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/client-contract";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(route, SerializeRequestPayload(createPayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, route));

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> UpdateClientContractAsync(
            Guid id,
            Guid contractId,
            ProjectClientContractUpdateDto updatePayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/client-contract/{contractId}";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(route, SerializeRequestPayload(updatePayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, route));

                return await MapApiEntityResponseAsync<IdResponseDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<bool>> DeleteClientContractAsync(
            Guid id,
            Guid contractId)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/client-contract/{contractId}";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .DeleteAsync(route);
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, route));

                return await MapApiEntityResponseAsync<bool>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<bool>(exception.Message);
            }
        }

        public async Task<Response<List<AttachmentDto>>> DeleteAttachmentsAsync(
            Guid entityId,
            EntityType entityType)
        {
            return await _apiAttachmentService.DeleteAttachmentRequestAsync(entityId, entityType);
        }
    }
}
