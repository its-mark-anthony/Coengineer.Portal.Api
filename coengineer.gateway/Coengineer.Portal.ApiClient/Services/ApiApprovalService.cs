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
        private readonly IApiApprovalPathService _apiApprovalPathService;

        public ApiApprovalService(
            HttpClient httpClient,
            IServiceProvider serviceProvider,
            IApiClientConfig apiConfig,

            IApiUserService apiUserService,
            IApiApprovalPathService apiApprovalPathService) :
          base(apiConfig.AdministrationUrl, 
              ApiConstants.ApiRouteApprovals,
              httpClient,
              serviceProvider)
        {
            _apiUserService = apiUserService;
            _apiApprovalPathService = apiApprovalPathService;
        }

        public async Task<Response<ApprovalHistoryDto>> DispatchApprovalActionAsync(ApprovalActionRequestDto request)
        {
            try
            {
                // Validate Action of Approval Path
                ValidateActionByEntity(request.EntityType, request.Action);

                // Validate Entity Data
                if (request.Action.Equals(ApprovalAction.Submit))
                    await ValidateEntityData(request.EntityId, request.EntityType);

                // Get Reference Id
                request.EntityReferenceId = await GetEntityReferenceId(request.EntityId, request.EntityType);

                // Validate Approval Path
                if (CommonUtility.GetEntityModuleApprovalPathTypes().Contains(request.EntityType))
                    await ValidateEntityApprovalPath(request.EntityReferenceId, request.EntityType);
                else
                    await ValidateUserApprovalPath(UserContext.UserId, request.EntityType);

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
                // Validate Action of Approval Path
                request.Data.ToList()
                    .ForEach(data => ValidateActionByEntity(data.EntityType, data.Action));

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
                        .InitializeFactories(ServiceProvider)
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

        public async Task ValidateUserApprovalPath(Guid? entityId, EntityType entityType)
        {
            var id = entityId ?? UserContext.UserId;
            var apiCriteria = new UserModuleApprovalPathsCriteriaDto() { ModuleCode = entityType };
            var response = await _apiUserService.GetAllUserModuleApprovalPathsAsync(id, apiCriteria);
            if (response.Failed || response.Data.IsNullOrEmpty())
                throw new Exception(Resource.GetString(CoreResource.InvalidRequestOnNoApprovalPath));
        }

        public async Task ValidateEntityApprovalPath(Guid? entityId, EntityType entityType)
        { 
            if (!entityId.HasValue)
                throw new Exception(Resource.GetString(CoreResource.InvalidApprovalRequestActionOnSubmit));

            var criteria = new EntityModuleApprovalPathsCriteriaDto()
            {
                EntityId = entityId,
                ModuleCode = entityType
            };
            var response = await _apiApprovalPathService.GetEntityApprovalPathsAsync(criteria);
            if (response.Failed || response.Data.IsNullOrEmpty())
                throw new Exception(Resource.GetString(CoreResource.InvalidRequestOnNoApprovalPath));
        }

        private void ValidateActionByEntity(EntityType entityType, ApprovalAction action)
        {
            var permissions = ApprovalActionPermissionFactory
                .InitializeFactories()
                .GetFactory(entityType)
                .GetApprovalActionPermissions();

            if (!permissions.Contains(action))
                throw new Exception(Resource.GetString(CoreResource.InvalidApprovalRequestActionPermission));
        }

        private async Task<Guid> GetEntityReferenceId(Guid? entityId, EntityType entityType)
        {
            if (!entityId.HasValue)
                throw new Exception(Resource.GetString(CoreResource.InvalidApprovalRequestActionOnSubmit));

            var approvalFactory = ApprovalEntityCreator
                .InitializeFactories(ServiceProvider)
                .GetApprovalEntity(entityType);
            return await approvalFactory.GetEntityReferenceId(entityId.Value);
        }

        private async Task ValidateEntityData(Guid? entityId, EntityType entityType)
        {
            if (!entityId.HasValue)
                throw new Exception(Resource.GetString(CoreResource.InvalidApprovalRequestActionOnSubmit));

            var approvalFactory = ApprovalEntityCreator
                .InitializeFactories(ServiceProvider)
                .GetApprovalEntity(entityType);
            var canBeSubmitted = await approvalFactory.ValidateEntryAsync(entityId.Value);

            if (!canBeSubmitted)
                switch (entityType)
                {
                    case EntityType.Timesheet:
                        throw new Exception(Resource.GetString(CoreResource.InvalidTimesheetSubmitRequest));
                    default:
                        throw new Exception(Resource.GetString(CoreResource.InvalidApprovalRequestInvalidEntry));
                }
        }
    }
}
