using System;
using System.Collections.Generic;
using System.Linq;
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
        private readonly IServiceProvider _serviceProvider;

        public ApiAttachmentService(
           HttpClient httpClient,
           IHttpClientOptions httpClientOptions,
           IApiClientConfig apiConfig,
           IMapper mapper,
           ILogger<ApiAttachmentService> logger,
           IServiceProvider serviceProvider) :
         base(httpClient,
             httpClientOptions,
             apiConfig.AdministrationUrl,
             ApiConstants.ApiRouteApprovals,
             mapper,
             logger)
        {
            _serviceProvider = serviceProvider;
        }


        public async Task<Response<List<AttachmentDto>>> DispatchAttachmentActionAsync(AttachmentActionRequestDto request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/{ ApiRoute }/action",
                        SerializeRequestPayload(request));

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

        public async Task<Response<List<AttachmentDto>>> SearchAttachmentsAsync(AttachmentsCriteria criteria)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync(
                    $"/{ ApiRoute }/search{criteria.ToQueryParameter()}");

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
    }
}
