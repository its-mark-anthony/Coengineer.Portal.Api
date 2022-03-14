using System;
using System.Collections.Generic;
using System.Linq;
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

        public async Task<Response<List<ClientPurchaseOrderDto>>> GetClientPurchaseOrderAsync(
            Guid id,
            ClientPurchaseOrderCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/client-purchase-order/{ criteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                var purchaseOrderResponse =
                    await MapApiEntityResponseAsync<List<ClientPurchaseOrderDto>>(apiResponse.Content);

                // Get Related Attachments
                foreach (var order in purchaseOrderResponse.Data)
                {
                    var attachmentCriteria = new AttachmentsCriteriaDto()
                    {
                        EntityId = order.Id,
                        EntityType = EntityType.Project
                    };
                    var attachmentResponse = await _apiAttachmentService.GetAttachmentsAsync(attachmentCriteria);
                    order.Attachments = attachmentResponse.Data;
                }

                return purchaseOrderResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ClientPurchaseOrderDto>>(exception.Message);
            }
        }

        public async Task<Response<ClientPurchaseOrderDto>> GetClientPurchaseOrderAsync(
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

                return await MapApiEntityResponseAsync<ClientPurchaseOrderDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientPurchaseOrderDto>(exception.Message);
            }
        }

        public async Task<Response<ClientPurchaseOrderDto>> CreateClientPurchaseOrderAsync(
            Guid id,
            ClientPurchaseOrderCreateDto createPayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/client-purchase-order";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(route, SerializeRequestPayload(createPayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, route));

                var content = await MapApiEntityResponseAsync<ClientPurchaseOrderDto>(response.Content);

                // Upload the Attachments
                await _apiAttachmentService.CreateAttachmentRequestAsync(content.Data.Id,
                    EntityType.Project,
                    createPayload.Attachments);

                return content;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientPurchaseOrderDto>(exception.Message);
            }
        }

        public async Task<Response<ClientPurchaseOrderDto>> UpdateClientPurchaseOrderAsync(
            Guid id,
            Guid purchaseOrderId,
            ClientPurchaseOrderUpdateDto updatePayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/client-purchase-order/{purchaseOrderId}";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(route, SerializeRequestPayload(updatePayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, route));
                var content = await MapApiEntityResponseAsync<ClientPurchaseOrderDto>(response.Content);

                // Upload new attachments and remove attachments
                await _apiAttachmentService.SaveAttachmentRequestAsync(
                    content.Data.Id, 
                    EntityType.Project,
                    updatePayload.Attachments);

                return content;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientPurchaseOrderDto>(exception.Message);
            }
        }

        public async Task<Response<ClientPurchaseOrderDto>> DeleteClientPurchaseOrderAsync(Guid id, Guid purchaseOrderId)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/client-purchase-order/{purchaseOrderId}";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .DeleteAsync(route);
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, route));

                // Delete related Attachments
                var deleteResponse = await DeleteAttachmentsAsync(purchaseOrderId, EntityType.Project);

                return await MapApiEntityResponseAsync<ClientPurchaseOrderDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientPurchaseOrderDto>(exception.Message);
            }
        }

        public async Task<Response<List<ClientContractDto>>> GetClientContractAsync(
            Guid id,
            ClientContractCriteriaDto criteria)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/client-contract/{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndpoint));

                var contractResponse = await MapApiEntityResponseAsync<List<ClientContractDto>>(apiResponse.Content);

                // Get Related Attachments
                foreach (var contract in contractResponse.Data)
                {
                    var attachmentCriteria = new AttachmentsCriteriaDto()
                    {
                        EntityId = contract.Id,
                        EntityType = EntityType.Project
                    };
                    var attachmentResponse = await _apiAttachmentService.GetAttachmentsAsync(attachmentCriteria);
                    contract.Attachments = attachmentResponse.Data;
                }

                return contractResponse;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ClientContractDto>>(exception.Message);
            }
        }

        public async Task<Response<ClientContractDto>> GetClientContractAsync(
            Guid id,
            Guid contractId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/client-contract/{contractId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, apiEndpoint, contractId));

                return await MapApiEntityResponseAsync<ClientContractDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientContractDto>(exception.Message);
            }
        }

        public async Task<Response<ClientContractDto>> CreateClientContractAsync(
            Guid id,
            ClientContractCreateDto createPayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/client-contract";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(route, SerializeRequestPayload(createPayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, route));
                var content = await MapApiEntityResponseAsync<ClientContractDto>(response.Content);

                // Upload the Attachments
                await _apiAttachmentService.CreateAttachmentRequestAsync(content.Data.Id,
                    EntityType.Project,
                    createPayload.Attachments);

                return content;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientContractDto>(exception.Message);
            }
        }

        public async Task<Response<ClientContractDto>> UpdateClientContractAsync(
            Guid id,
            Guid contractId,
            ClientContractUpdateDto updatePayload)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/client-contract/{contractId}";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(route, SerializeRequestPayload(updatePayload));
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, route));
                var content = await MapApiEntityResponseAsync<ClientContractDto>(response.Content);

                // Upload new attachments and remove attachments
                await _apiAttachmentService.SaveAttachmentRequestAsync(
                    content.Data.Id, 
                    EntityType.Project,
                    updatePayload.Attachments);

                return content;
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientContractDto>(exception.Message);
            }
        }

        public async Task<Response<ClientContractDto>> DeleteClientContractAsync(Guid id, Guid contractId)
        {
            try
            {
                var route = $"/{ ApiRoute }/{ id }/client-contract/{contractId}";
                var response = await ApiHttpClient(ApiRequester.Admin)
                    .DeleteAsync(route);
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, route));

                // Delete related Attachments
                var deleteResponse = await DeleteAttachmentsAsync(contractId, EntityType.Project);

                return await MapApiEntityResponseAsync<ClientContractDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientContractDto>(exception.Message);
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
