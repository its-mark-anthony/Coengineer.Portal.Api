using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using AutoMapper;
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
           IHttpClientOptions httpClientOptions,
           IApiClientConfig apiConfig,
           IMapper mapper,
           ILogger<ApiAttachmentService> logger) :
         base(httpClient,
             httpClientOptions,
             apiConfig.AdministrationUrl,
             ApiConstants.ApiRouteAttachments,
             mapper,
             logger)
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

        public async Task<Response<JobSummaryDto>> UploadAttachmentAsync(AttachmentUploadJobDto attachment)
        {
            try
            {
                var apiResponse = await ApiHttpClient()
                    .PostAsync($"/{ ApiRoute }/job", SerializeRequestPayload(attachment));

                return apiResponse.IsSuccessStatusCode ?
                     await MapApiEntityResponseAsync<JobSummaryDto>(apiResponse.Content) :
                     MapApiErrorEntityResponse<JobSummaryDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<JobSummaryDto>(exception.Message);
            }
        }

        public async Task<Response<AttachmentDto>> UploadAttachmentAsync(AttachmentUploadDto payload)
        {
            return await CreateEntityAsync<AttachmentDto, AttachmentUploadDto>(
                payload, 
                ApiRequester.Admin);
        }

        public async Task<Response<List<AttachmentDto>>> UploadAttachmentsAsync(AttachmentUploadRequestsDto attachments)
        {
            try
            {
                var apiResponse = await ApiHttpClient()
                    .PostAsync($"/{ ApiRoute }", SerializeRequestPayload(attachments));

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
    }
}
