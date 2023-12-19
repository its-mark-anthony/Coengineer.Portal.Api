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
    public class ApiApprovalService : ApiClientBase, IApiApprovalService
    {
        private readonly IApiUserService _apiUserService;

        public ApiApprovalService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,

            IApiUserService apiUserService) :
          base(apiConfig.AdministrationUrl, 
              ApiConstants.ApiRouteApprovals,
              httpClient,
              serviceProvider)
        {
            _apiUserService = apiUserService;
        }

        public async Task<Response<ApprovalHistoryDto>> DispatchApprovalActionAsync(ApprovalActionRequestDto request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/{ ApiRoute }/action",
                        SerializeRequestPayload(request));

                return apiResponse.IsSuccessStatusCode ?
                     await MapApiEntityResponseAsync<ApprovalHistoryDto>(apiResponse.Content) :
                     MapApiErrorEntityResponse<ApprovalHistoryDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalHistoryDto>(exception.Message);
            }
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

        public async Task<Response<IdResponseDto>> PatchApprovalStatusAsync(Guid id, ApprovalStatusPatchDto payload)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PatchAsync($"/{ApiRoute}/{id}",
                        SerializeRequestPayload(payload));
                return apiResponse.IsSuccessStatusCode ?
                     await MapApiEntityResponseAsync<IdResponseDto>(apiResponse.Content) :
                     MapApiErrorEntityResponse<IdResponseDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<IdResponseDto>(exception.Message);
            }
        }

        public async Task<Response<JobSummaryDto>> DispatchApprovalActionsSelectAllAsync(ApprovalActionSelectAllRequestsDto request)
        {
            try
            {
                // Get ApprovalQueues of User 
                var approvalQueuesResponse = await GetAllApprovalQueuesAsync(new ApprovalQueueCriteria
                {
                    Others = request.Others,
                    IncludeOthersApproval = request.IncludeOthersApproval,
                    TargetEntityType = request.TargetEntityType,
                    EntityType = request.EntityType,
                });

                if (approvalQueuesResponse.Failed || approvalQueuesResponse.Data.IsNullOrEmpty())
                {
                    return MapApiErrorEntityResponse<JobSummaryDto>(approvalQueuesResponse.Errors.FirstOrDefault().Message);
                }

                var approvalActionRequest = new ApprovalActionRequestsDto
                {
                    Data = approvalQueuesResponse.Data.Select(a => new ApprovalActionRequestDto()
                    {
                        EntityId = a.EntityId,
                        EntityType = a.EntityType,
                        Action = request.Action,
                        Comment = request.Comment,
                    }).ToArray(),
                    JobId = request.JobId,
                    ReferenceObject = request.ReferenceObject,
                };

                var apiResponse = await ApiHttpClient().PostAsync($"/{ApiRoute}/actions",
                        SerializeRequestPayload(approvalActionRequest));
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

        public async Task<Response<ApprovalStatusDto>> GetAllApprovalStatusAsync(ApprovalStatusRequestDto request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync(
                    $"/{ ApiRoute }/entity-status{ request.ToQueryParameter() }");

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

        public async Task<Response<List<ApprovalQueueDto>>> GetAllApprovalQueuesAsync(
            ApprovalQueueCriteria request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync($"/{ ApiRoute }/queues{request.ToQueryParameter()}");
                if (!apiResponse.IsSuccessStatusCode)
                {
                    return MapApiErrorEntityResponse<List<ApprovalQueueDto>>(apiResponse.ReasonPhrase);
                }
                return await MapApiEntityResponseAsync<List<ApprovalQueueDto>>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<ApprovalQueueDto>>(exception.Message);
            }
        }

        public async Task<Response<ApprovalStatisticsDto>> GetAllApprovalStatisticsAsync(
            ApprovalStatisticsRequestDto request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync(
                    $"/{ ApiRoute }/statistics{request.ToQueryParameter()}");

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

        public async Task<Response<List<ApprovalHistoryDto>>> GetAllApprovalHistoriesAsync(
            ApprovalHistoriesCriteria criteria)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync($"/{ ApiRoute }/histories{criteria.ToQueryParameter()}");

                return apiResponse.IsSuccessStatusCode ?
                    await MapApiCollectionResponseAsync<ApprovalHistoryDto>(apiResponse.Content) :
                    MapApiErrorCollectionResponse<ApprovalHistoryDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ApprovalHistoryDto>(exception.Message);
            }
        }

        public async Task ValidateUserApprovalPath(Guid? entityId, EntityType entityType)
        {
            var id = entityId ?? UserContext.UserId;
            var apiCriteria = new UserModuleApprovalPathsCriteriaDto() { TargetEntityType = entityType };
            var response = await _apiUserService.GetAllUserModuleApprovalPathsAsync(id, apiCriteria);
            if (response.Failed || response.Data.IsNullOrEmpty())
                throw new Exception(Resource.GetString(CoreResource.InvalidRequestOnNoApprovalPath));
        }

        public async Task<Response<List<ApproverSubStatusesDto>>> GetApproversStatusesAsync(Guid id, ApprovalStatusFilterDto filter)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync(
                    $"/{ApiRoute}/{id}/statuses/{filter.ToQueryParameter()}");

                return apiResponse.IsSuccessStatusCode ?
                     await MapApiCollectionResponseAsync<ApproverSubStatusesDto>(apiResponse.Content) :
                     MapApiErrorCollectionResponse<ApproverSubStatusesDto>(apiResponse.ReasonPhrase);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<ApproverSubStatusesDto>(exception.Message);
            }
        }
    }
}
