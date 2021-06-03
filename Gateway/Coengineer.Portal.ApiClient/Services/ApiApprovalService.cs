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
    public class ApiApprovalService : ApiClientBase, IApiApprovalService
    {
        public ApiApprovalService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiApprovalService> logger) :
          base(httpClient, 
              httpClientOptions, 
              apiConfig.AdministrationUrl, 
              ApiConstants.ApiRouteApprovals, 
              mapper, 
              logger)
        {
        }

        public async Task<Response<JobSummaryDto>> DispatchApprovalActionsAsync(ApprovalActionRequestsDto request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/{ ApiRoute }/actions",
                        SerializeRequestPayload(request));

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

        public async Task<Response<ApprovalStatusDto>> SearchApprovalStatusAsync(ApprovalStatusRequestDto request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/{ ApiRoute }/entity-status",
                        SerializeRequestPayload(request));

                return apiResponse.IsSuccessStatusCode ?
                     await MapApiEntityResponseAsync<ApprovalStatusDto>(apiResponse.Content) :
                     MapApiErrorEntityResponse<ApprovalStatusDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalStatusDto>(exception.Message);
            }
        }

        public async Task<Response<List<ApprovalStatusDto>>> SearchApprovalStatusesAsync(ApprovalStatusesRequestDto request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/{ ApiRoute }/entity-statuses",
                        SerializeRequestPayload(request));

                return apiResponse.IsSuccessStatusCode ?
                     await MapApiEntityResponseAsync<List<ApprovalStatusDto>>(apiResponse.Content) :
                     MapApiErrorEntityResponse<List<ApprovalStatusDto>>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ApprovalStatusDto>>(exception.Message);
            }
        }

        public async Task<Response<List<ApprovalQueueDto>>> SearchApprovalQueuesAsync(
            ApprovalQueueCriteriaDto request)
        {
            try
            {
                var mappedRequest = Mapper.Map<ApprovalQueueCriteria>(request);
                mappedRequest.ApproverUserId = UserContext.GetInstance().UserId;

                var apiResponse = await ApiHttpClient().PostAsync($"/{ ApiRoute }/queues", 
                    SerializeRequestPayload(mappedRequest));

                // TODO(apascual): Add a factory method here to request from other resources of the object


                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<List<ApprovalQueueDto>>(apiResponse.Content) :
                    MapApiErrorEntityResponse<List<ApprovalQueueDto>>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ApprovalQueueDto>>(exception.Message);
            }
        }

        public async Task<Response<ApprovalStatisticsDto>> SearchApprovalStatisticsAsync(
            ApprovalStatisticsRequestDto request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/{ ApiRoute }/statistics",
                    SerializeRequestPayload(request));

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiEntityResponseAsync<ApprovalStatisticsDto>(apiResponse.Content) :
                    MapApiErrorEntityResponse<ApprovalStatisticsDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalStatisticsDto>(exception.Message);
            }
        } 
    }
}
