using System;
using System.Collections.Generic;
using System.IO;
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
            : base(apiConfig.ProjectUrl,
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
                    order.Attachments = await GetAttachmentsAsync(order.Id, EntityType.Project);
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
                await CreateAttachmentsAsync(content.Data.Id,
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
                await SaveAttachmentsAsync(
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
                    contract.Attachments = await GetAttachmentsAsync(contract.Id, EntityType.Project);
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
                await CreateAttachmentsAsync(content.Data.Id,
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
                await SaveAttachmentsAsync(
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

                var deleteResponse = await DeleteAttachmentsAsync(contractId, EntityType.Project);

                return await MapApiEntityResponseAsync<ClientContractDto>(response.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ClientContractDto>(exception.Message);
            }
        }

        private async Task<IList<AttachmentDto>> GetAttachmentsAsync(Guid entityId, EntityType entityType)
        {
            var criteria = new AttachmentsCriteriaDto()
            {
                EntityId = entityId,
                EntityType = entityType
            };
            var attachments = await _apiAttachmentService.GetAttachmentsAsync(criteria);
            return attachments.Data;
        }

        private async Task<Response<List<AttachmentDto>>> CreateAttachmentsAsync(
            Guid entityId,
            EntityType entityType,
            IEnumerable<AttachmentRequestDto> attachmentCreateList)
        {
            if (attachmentCreateList.IsNullOrEmpty()) return null;

            var createAttachments = attachmentCreateList
                .Where(entity => !entity.IsExisting)
                .Select(create => new AttachmentUploadDto()
                {
                    EntityId = entityId,
                    EntityType = entityType,
                    FileName = create.FileName,
                    SavedFileName = AddTimeStamp(create.FileName),
                    Content = create.HasContent ?
                                Convert.FromBase64String(create.Base64Contents) : null
                });

            var response = await _apiAttachmentService.UploadAttachmentsAsync(new AttachmentUploadRequestsDto()
            {
                Attachments = createAttachments
            });

            return response;
        }

        private async Task<Response<List<AttachmentDto>>> SaveAttachmentsAsync(
            Guid entityId, 
            EntityType entityType,
            IEnumerable<AttachmentRequestDto> attachmentSaveList)
        {
            // Delete removed attachments
            var deleteResponse = await DeleteAttachmentsAsync(entityId, entityType, attachmentSaveList);

            // Create new attachments
            if (attachmentSaveList.IsNullOrEmpty())
                return Response<List<AttachmentDto>>.Success(new List<AttachmentDto>());

            var createAttachments = attachmentSaveList
                .Where(entity => !entity.IsExisting)
                .Select(create => new AttachmentUploadDto()
                {
                    EntityId = entityId,
                    EntityType = entityType,
                    FileName = create.FileName,
                    SavedFileName = AddTimeStamp(create.FileName),
                    Content = create.HasContent ?
                                Convert.FromBase64String(create.Base64Contents) : null
                });

            var response = await _apiAttachmentService.UploadAttachmentsAsync(new AttachmentUploadRequestsDto()
            {
                Attachments = createAttachments
            });

            return response;
        }

        public async Task<Response<List<AttachmentDto>>> DeleteAttachmentsAsync(
            Guid entityId, 
            EntityType entityType,
            IEnumerable<AttachmentRequestDto> attachmentSaveList = null)
        {
            // Get existing attachment of client engagement
            var allAttachments = await GetAttachmentsAsync(entityId, entityType);

            // Remove not found attachments
            var removeAttachments = allAttachments.Where(source => (attachmentSaveList != null) ?
                !attachmentSaveList.Any(attachment => attachment.Id.HasValue ?
                        attachment.Id.Value.Equals(source.Id) : false) : true)
                .ToList();

            if (!removeAttachments.IsNullOrEmpty())
            {
                foreach (var record in removeAttachments)
                {
                    await _apiAttachmentService.DeleteAttachmentAsync(record.Id);
                }
            }

            return Response<List<AttachmentDto>>.Success(removeAttachments, removeAttachments.Count);
        }

        private string AddTimeStamp(string filename)
        {
            var name = Path.GetFileNameWithoutExtension(filename);
            var extension = Path.GetExtension(filename);

            return $"{name}-{NodatimeUtility.GetTimestamp()}{extension}";
        }
    }
}
