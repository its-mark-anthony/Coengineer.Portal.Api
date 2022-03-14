using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiAttachmentService : ApiClientBase, IApiAttachmentService
    {
        public ApiAttachmentService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) :
          base(apiConfig.AdministrationUrl,
             ApiConstants.ApiRouteAttachments,
             httpClient, 
             serviceProvider)
        {
        }

        public async Task<Response<List<AttachmentDto>>> GetAttachmentsAsync(AttachmentsCriteriaDto criteria)
        {
            try
            {
                var apiCriteria = Mapper.Map<AttachmentsCriteria>(criteria);
                var apiEndpoint = $"/{ApiRoute}{ apiCriteria.ToQueryParameter() }";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<AttachmentDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<AttachmentDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<AttachmentDto>>(exception.Message);
            }
        }

        public async Task<Response<AttachmentDto>> GetAttachmentAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient()
                    .GetAsync($"/{ ApiRoute }/{id}");

                return apiResponse.IsSuccessStatusCode ?
                     await MapApiEntityResponseAsync<AttachmentDto>(apiResponse.Content) :
                     MapApiErrorEntityResponse<AttachmentDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<AttachmentDto>(exception.Message);
            }
        }

        public async Task<Response<AttachmentDto>> UploadAttachmentAsync(AttachmentUploadDto payload)
        {
            return await CreateEntityAsync<AttachmentDto, AttachmentUploadDto>(
                payload,
                ApiRequester.Admin);
        }

        public async Task<Response<List<AttachmentDto>>> UploadAttachmentsAsync(
            AttachmentUploadRequestsDto attachments)
        {
            try
            {
                var apiResponse = await ApiHttpClient()
                    .PostAsync($"/{ ApiRoute }/list", SerializeRequestPayload(attachments));

                return apiResponse.IsSuccessStatusCode ?
                     await MapApiEntityResponseAsync<List<AttachmentDto>>(apiResponse.Content) :
                     MapApiErrorEntityResponse<List<AttachmentDto>>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<AttachmentDto>>(exception.Message);
            }
        }

        public async Task<Response<AttachmentDto>> DeleteAttachmentAsync(Guid id)
        {
            return await DeleteEntityAsync<AttachmentDto>(id);
        }

        public async Task<Response<List<AttachmentDto>>> CreateAttachmentRequestAsync(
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
                    SavedFileName = CommonUtility.AddTimeStamp(create.FileName),
                    Content = create.HasContent ?
                                Convert.FromBase64String(create.Base64Contents) : null
                });

            var response = new AttachmentUploadRequestsDto() { Attachments = createAttachments };
            return await UploadAttachmentsAsync(response);
        }

        public async Task<Response<List<AttachmentDto>>> SaveAttachmentRequestAsync(
             Guid entityId,
             EntityType entityType,
             IEnumerable<AttachmentRequestDto> attachments)
        {
            // Delete removed attachments
            var deleteResponse = await DeleteAttachmentRequestAsync(entityId, entityType, attachments);

            // Create new attachments
            if (attachments.IsNullOrEmpty())
                return Response<List<AttachmentDto>>.Success(new List<AttachmentDto>());

            return await CreateAttachmentRequestAsync(entityId, entityType, attachments);
        }

        public async Task<Response<List<AttachmentDto>>> DeleteAttachmentRequestAsync(
             Guid entityId,
             EntityType entityType,
             IEnumerable<AttachmentRequestDto> attachmentSaveList = null)
        {
            // Get existing attachment of client engagement
            var criteria = new AttachmentsCriteriaDto() { EntityId = entityId, EntityType = entityType };
            var allAttachments = await GetAttachmentsAsync(criteria);
            if (allAttachments.Failed)
                return allAttachments;

            // Determine removed attachments
            var removeAttachments = allAttachments.Data?.Where(source => (attachmentSaveList != null) ?
                !attachmentSaveList.Any(attachment => attachment.Id.HasValue ?
                        attachment.Id.Value.Equals(source.Id) : false) : true)
                .ToList();

            // Remove the attachments
            if (!removeAttachments.IsNullOrEmpty())
                foreach (var record in removeAttachments)
                    await DeleteAttachmentAsync(record.Id);

            return Response<List<AttachmentDto>>.Success(removeAttachments, removeAttachments.Count);
        }
    }
}
