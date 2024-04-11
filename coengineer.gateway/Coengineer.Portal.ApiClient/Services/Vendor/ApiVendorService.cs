using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public class ApiVendorService : ApiClientBase, IApiVendorService
    {
        public ApiVendorService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig) 
            : base(apiConfig.AdministrationUrl, 
                ApiConstants.ApiRouteVendors, 
                httpClient, 
                serviceProvider)
        {
        }

        public async Task<Response<List<VendorDto>>> GetVendorsAsync(VendorCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<VendorDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<VendorDto>(exception.Message);
            }
        }

        public async Task<Response<VendorDto>> GetVendorAsync(Guid id)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, id));

                return await MapApiEntityResponseAsync<VendorDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<VendorDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateVendorAsync(VendorCreateDto payload)
        {
            try
            {
                return await CreateEntityAsync<IdResponseDto, VendorCreateDto>(payload);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> UpdateVendorAsync(Guid id, VendorUpdateDto payload)
        {
            try
            {
                return await UpdateEntityAsync<IdResponseDto, VendorUpdateDto>(id, payload);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> PatchVendorAsync(
             Guid id,
             VendorPatchDto payload)
        {
            try
            {
                return await PatchEntityAsync<IdResponseDto, VendorPatchDto>(
                    id, payload, ApiRequester.Admin);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> DeleteVendorAsync(Guid id)
        {
            try
            {
                return await DeleteEntityAsync<IdResponseDto>(id);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<List<VendorContactDto>>> GetVendorContactsAsync(Guid id, VendorContactCriteriaDto criteria)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/contacts{criteria.ToQueryParameter()}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<VendorContactDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<VendorContactDto>(exception.Message);
            }
        }

        public async Task<Response<VendorContactDto>> GetVendorContactAsync(Guid id, Guid contactId)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}/contacts/{contactId}";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, id));

                return await MapApiEntityResponseAsync<VendorContactDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<VendorContactDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> CreateVendorContactAsync(Guid id, VendorContactCreateDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/contacts";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> UpdateVendorContactAsync(Guid id, Guid contactId, VendorContactUpdateDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/contacts/{contactId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PutAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> PatchVendorContactAsync(
            Guid id,
            Guid contactId,
            VendorContactPatchDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/lineItems/{contactId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PatchAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.PatchEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> DeleteVendorContactAsync(Guid id, Guid contactId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/contacts/{contactId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).DeleteAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<List<AttachmentDto>>> GetVendorAttachmentsAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/attachments";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiCollectionResponseAsync<AttachmentDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<AttachmentDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> UploadVendorAttachmentsAsync(Guid id, AttachmentRequestsDto payload)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/attachments";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(apiEndPoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.CreateEntityError, id));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<IdResponseDto>> RemoveVendorAttachmentAsync(Guid id, Guid attachmentId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/attachments/{attachmentId}";
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).DeleteAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DeleteEntityError, apiEndPoint));

                return await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<AttachmentDto>> DownloadVendorAttachmentFileAsync(Guid id, Guid attachmentId)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/attachments/{attachmentId}/download";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiEntityResponseAsync<AttachmentDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<AttachmentDto>(exception.Message);
            }
        }

        public async Task<Response<AttachmentDto>> DownloadVendorAttachmentByZipAsync(Guid id)
        {
            try
            {
                var apiEndPoint = $"/{ApiRoute}/{id}/attachments/download";
                var apiResponse = await ApiHttpClient().GetAsync(apiEndPoint);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError, apiEndPoint));

                return await MapApiEntityResponseAsync<AttachmentDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<AttachmentDto>(exception.Message);
            }
        }
    }
}
