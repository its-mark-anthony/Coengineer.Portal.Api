using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.ApiClient
{
    public class ApiApprovalService : ApiClientBase, IApiApprovalService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IApiUserService _apiUserService;

        public ApiApprovalService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IMapper mapper,
            ILogger<ApiApprovalService> logger,
            IServiceProvider serviceProvider,
            IApiUserService apiUserService) :
          base(httpClient, 
              httpClientOptions, 
              apiConfig.AdministrationUrl, 
              ApiConstants.ApiRouteApprovals, 
              mapper, 
              logger)
        {
            _serviceProvider = serviceProvider; 
            _apiUserService = apiUserService;
        }

        public async Task<Response<ApprovalHistoryDto>> DispatchApprovalActionAsync(ApprovalActionRequestDto request)
        {
            try
            {
                await ValidateUserApprovalPath(UserContext.GetInstance().UserId, request.EntityType);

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

                // Group records to get the benefit of its performance
                var approvalResources = new List<EntityBaseDto>();
                var approvalQueues = await MapApiEntityResponseAsync<List<ApprovalQueueDto>>(apiResponse.Content);
                var entityRecordGroups = approvalQueues.Data
                    ?.GroupBy(entity => entity.EntityType)
                    ?.ToList();

                entityRecordGroups?.ForEach(group =>
                {
                    var entityRecordIds = group.Select(entity => entity.EntityId).ToList();
                    var approvalFactory = ApprovalEntityCreator
                        .InitializeFactories(_serviceProvider)
                        .GetApprovalEntity(group.Key);
                    var obtainedRecords = approvalFactory.GetEntitiesAsync<EntityBaseDto>(entityRecordIds).Result;
                    approvalResources.AddRange(obtainedRecords);
                });

                // Update the corresponding reference of the approval queue object
                if (!approvalResources.IsNullOrEmpty())
                {
                    approvalQueues.Data.ForEach(dataRecord =>
                    {
                        dataRecord.EntityObject = approvalResources.Find(entity => entity.Id == dataRecord.EntityId);
                    });
                }
                return approvalQueues;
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
            ApprovalHistoriesCriteria request)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/{ ApiRoute }/histories",
                    SerializeRequestPayload(request));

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

        public async Task ValidateUserApprovalPath(Guid? userId, ModuleCode moduleCode)
        {
            var id = userId ?? UserContext.GetInstance().UserId;
            var apiCriteria = new UserModuleApprovalPathsCriteria() { EntityType = moduleCode };
            var response = await _apiUserService.GetAllUserModuleApprovalPathsAsync(id, apiCriteria);
            if (response.Failed || response.Data.IsNullOrEmpty())
            {
                throw new Exception(Resource.GetString(CoreResource.InvalidRequestOnNoApprovalPath));
            }
        }
    }
}
