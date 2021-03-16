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
    public class ApiTimeoffService : ApiClientFactoryBase<
        TimeoffDto,
        TimeoffDetailsDto,
        TimeoffCreateDto,
        TimeoffUpdateDto,
        TimeoffsCriteria>, IApiTimeoffService
    {
        private readonly ILogger<ApiTimeoffService> _logger;
        private readonly IApiUserService _apiUserService;
        private readonly IApiModuleService _apiModuleService;
        private readonly IApiApproverService _apiApproverService;
        private readonly IApiApprovalPathService _apiApprovalPathService;
        private readonly IApiApprovalHistoryService _apiApprovalHistoryService;

        public ApiTimeoffService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IApiModuleService apiModuleService,
            IApiApproverService apiApproverService,
            IApiApprovalPathService apiApprovalPathService,
            IApiApprovalHistoryService apiApprovalHistoryService,
            IApiUserService apiUserService,
            ILogger<ApiTimeoffService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.TimesheetUrl, ApiConstants.ApiRouteTimeOffs)
        {
            _logger = logger;
            _apiUserService = apiUserService;
            _apiModuleService = apiModuleService;
            _apiApproverService = apiApproverService;
            _apiApprovalPathService = apiApprovalPathService;
            _apiApprovalHistoryService = apiApprovalHistoryService;
        }

        public override async Task<ServiceEntityResponse<TimeoffDetailsDto>> GetEntityAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var endpoint = $"/{ApiRoute}/{id}";
                var response = await ApiHttpClient(requester).GetAsync(endpoint);
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

                var timeoffResponse = await MapApiEntityResponseAsync<TimeoffDetailsDto>(response.Content);
                if (timeoffResponse.Data != null)
                    await UpdateTimeoffHistories(timeoffResponse.Data);
                else
                    return timeoffResponse;

                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var userApprovalPath = await _apiApprovalPathService.GetUserApprovalPathAsync(
                    timeoffResponse.Data.UserId,
                    moduleResponse.Data.Id);
                if (!userApprovalPath.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(
                        AdministrationResource.UserApprovalPathNotFound,
                        timeoffResponse.Data.UserId));
                }

                var approvalPath = userApprovalPath.Data.ApprovalPathItems
                    .FirstOrDefault(pathItem => pathItem.ApprovalOrderNumber == timeoffResponse.Data.ApprovalSequenceNumber);
                if (approvalPath != null)
                {
                    timeoffResponse.Data.PendingApproverId = approvalPath.Approver.User.Id;
                    timeoffResponse.Data.PendingApproverName = approvalPath.Approver.User.FullName;
                }

                return timeoffResponse;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimeoffDetailsDto>> CreateTimeOffRangeAsync(TimeoffCreateDto payload)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(
                        Resource.GetString(CoreResource.CreateEntityError, apiEndpoint));
                }
                return await MapApiCollectionResponseAsync<TimeoffDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Cancels Timeoff based on id provided
        /// </summary>
        /// <param name="id">Id to be cancelled</param>
        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/timeoffs/cancel/{ id }", null);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.UpdateEntityError, "timeoffs/cancel", id));

                var timeoffResponse = await MapApiEntityResponseAsync<TimeoffDetailsDto>(apiResponse.Content);
                if (timeoffResponse.Data != null)
                    await UpdateTimeoffHistories(timeoffResponse.Data);

                return timeoffResponse;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Gets timeoff approval paths
        /// </summary>
        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetTimeoffApprovalPathAsync()
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var user = UserContext.GetInstance();
                var requester = user.HasPermission(PermissionCode.TimeOffManage) ? ApiRequester.Admin : ApiRequester.Secured;
                var approversResponse = await _apiUserService.GetUserModuleApprovalPathAsync(
                    user.UserId,
                    moduleResponse.Data.Id,
                    requester);
                if (!approversResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError,
                        $"approvers/user={ user.UserId }&moduleId={ moduleResponse.Data.Id }"));

                return approversResponse;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Gets the timeoff approval queue summary information
        /// </summary>
        /// <param name="request">Request payload to be obtained</param>
        public async Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetTimeoffApprovalQueueSummaryAsync(
            DbRequest<TimeoffsCriteria> request)
        {
            try
            {
                var approvalPathSumaries = await GetApprovalPathSummariesAsync();
                if (approvalPathSumaries.ApprovalPathSummaries.IsNullOrEmpty())
                    return new ServiceCollectionResponse<TimeoffApprovalQueueDto>();

                var timeoffResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(request.ToParameterQueryString("/timeoffs/approval-queue-summary"),
                        SerializeRequestPayload(approvalPathSumaries));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timeoffs"));

                var timeoffs = await MapApiCollectionResponseAsync<TimeoffApprovalQueueDto>(timeoffResponse.Content);
                if (timeoffs.Data.IsNullOrEmpty()) return timeoffs;

                var userCriteria = new UsersCriteria()
                {
                    Ids = timeoffs.Data.Select(timeoff => timeoff.UserId).Distinct()
                };
                var users = await _apiUserService.GetEntitiesAsync(
                    new DbRequest<UsersCriteria>(userCriteria), ApiRequester.Admin);

                foreach (var timeoff in timeoffs.Data)
                {
                    var user = users.Data.FirstOrDefault(userData => userData.Id == timeoff.UserId);
                    if (user != null)
                        timeoff.UserFullName = user.FullName;
                }

                return timeoffs;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffApprovalQueueDto>(exception.Message);
            }
        }

        /// <summary>
        /// Gets time off approval queue based on request payload
        /// </summary>
        /// <param name="request">Request payload to be obtained</param>
        public async Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> GetTimeoffApprovalQueueAsync(
            DbRequest<TimeoffsCriteria> request)
        {
            try
            {
                var approvalPathSumaries = await GetApprovalPathSummariesAsync();
                if (approvalPathSumaries.ApprovalPathSummaries.IsNullOrEmpty())
                    return new ServiceCollectionResponse<TimeoffApprovalQueueDto>();

                var timeoffResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(request.ToParameterQueryString("/timeoffs/approval-queue"),
                        SerializeRequestPayload(approvalPathSumaries));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timeoffs"));

                var timeoffs = await MapApiCollectionResponseAsync<TimeoffApprovalQueueDto>(timeoffResponse.Content);
                if (timeoffs.Data.IsNullOrEmpty()) return timeoffs;

                var userCriteria = new UsersCriteria()
                {
                    Ids = timeoffs.Data.Select(timeoff => timeoff.UserId).Distinct()
                };
                var users = await _apiUserService.GetEntitiesAsync(
                    new DbRequest<UsersCriteria>(userCriteria), ApiRequester.Admin);

                var histories = await _apiApprovalHistoryService.GetLatestApprovalHistoriesAsync(
                    timeoffs.Data.Select(timeoff => timeoff.Id));
                foreach (var timeoff in timeoffs.Data)
                {
                    var user = users.Data.FirstOrDefault(userData => userData.Id == timeoff.UserId);
                    if (user != null)
                        timeoff.UserFullName = user.FullName;

                    var latestHistory = histories.Data.Where(history => history.EntityId == timeoff.Id);
                    if (latestHistory == null)
                        continue;

                    var lastProcessor = ApprovalUtility.GetLastProcessor(latestHistory,
                        timeoff.UserId,
                        approvalPathSumaries.ApprovalPathSummaries);
                    if (lastProcessor != null)
                    {
                        timeoff.ProcessedById = lastProcessor.User.Id;
                        timeoff.ProcessedBy = lastProcessor.User.FullName;
                    }
                }

                return timeoffs;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffApprovalQueueDto>(exception.Message);
            }
        }

        /// <summary>
        /// Approve specified timeoff with timeoff status update
        /// </summary>
        /// <param name="id">Id of the time off to be approved</param>
        /// <param name="approveInfo">Update payload of the timeoff</param>
        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffStatusUpdate approveInfo)
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var timeoffByIdResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/timeoffs/{id}");
                if (!timeoffByIdResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));

                var timeoff = await MapApiEntityResponseAsync<TimeoffDetailsDto>(timeoffByIdResponse.Content);
                var approvalPathResponse = await _apiUserService.GetUserModuleApprovalPathAsync(
                    timeoff.Data.UserId,
                    moduleResponse.Data.Id,
                    ApiRequester.Admin);
                if (!approvalPathResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError,
                        $"approvers/user={ timeoff.Data.UserId }&moduleId={ moduleResponse.Data.Id }"));

                var currentUserId = UserContext.GetInstance().UserId;
                var approvalPathItem = approvalPathResponse.Data.ApprovalPathItems
                    .FirstOrDefault(pathItem => pathItem.Approver.UserId == currentUserId);
                if (approvalPathItem == null)
                {
                    return MapApiUnprocessableEntityResponse<TimeoffDetailsDto>(
                        Resource.GetString(CoreResource.RequestUnauthorized));
                }

                // TODO: Remove this during Approval Rewrite
                var finalApprovalSequence = approvalPathResponse.Data.ApprovalPathItems.Max(pathItem => pathItem.ApprovalOrderNumber);
                var statusUpdateDetailed = new TimeoffApproveDto()
                {
                    ApproverId = approvalPathItem.ApproverId,
                    ApproverSequenceNumber = approvalPathItem.ApprovalOrderNumber,
                    FinalApprovalSequence = finalApprovalSequence,
                    StatusUpdate = approveInfo
                };

                var timeoffResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync($"/timeoffs/{ id }/approve",
                    SerializeRequestPayload(statusUpdateDetailed));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.ApproveEntityError, "timeoffs", id));

                var timeoffRetrieved = await MapApiEntityResponseAsync<TimeoffDetailsDto>(timeoffResponse.Content);
                if (timeoffRetrieved.Data != null)
                    await UpdateTimeoffHistories(timeoffRetrieved.Data);

                return timeoffRetrieved;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Rejects the timeoff based on information provided
        /// </summary>
        /// <param name="id">Id of the time off to be rejected</param>
        /// <param name="rejectInfo">Reject payload of the timeoff</param>
        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffStatusUpdate rejectInfo)
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var timeoffByIdResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/timeoffs/{id}");
                if (!timeoffByIdResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));

                var timeoff = await MapApiEntityResponseAsync<TimeoffDetailsDto>(timeoffByIdResponse.Content);
                var approvalPathResponse = await _apiUserService.GetUserModuleApprovalPathAsync(
                    timeoff.Data.UserId,
                    moduleResponse.Data.Id,
                    ApiRequester.Admin);
                if (!approvalPathResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError,
                        $"approvers/user={ timeoff.Data.UserId }&moduleId={ moduleResponse.Data.Id }"));

                var currentUserId = UserContext.GetInstance().UserId;
                var approvalPathItem = approvalPathResponse.Data.ApprovalPathItems
                    .FirstOrDefault(pathItem => pathItem.Approver.UserId == currentUserId);
                if (approvalPathItem == null)
                    return MapApiUnprocessableEntityResponse<TimeoffDetailsDto>(Resource.GetString(CoreResource.RequestUnauthorized));

                var statusUpdateDetailed = new TimeoffRejectDto()
                {
                    ApproverId = approvalPathItem.ApproverId,
                    ApproverSequenceNumber = approvalPathItem.ApprovalOrderNumber,
                    StatusUpdate = rejectInfo
                };

                var timeoffResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync($"/timeoffs/{ id }/reject",
                    SerializeRequestPayload(statusUpdateDetailed));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RejectEntityError, "timeoffs", id));

                var timeoffRetrieved = await MapApiEntityResponseAsync<TimeoffDetailsDto>(timeoffResponse.Content);
                if (timeoffRetrieved.Data != null)
                    await UpdateTimeoffHistories(timeoffRetrieved.Data);

                return timeoffRetrieved;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Gets the approver's timeoff statistics based on the provided query
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        public async Task<ServiceEntityResponse<TimeoffStatisticsDto>> GetApprovalStatisticsAsync()
        {
            try
            {
                var userId = UserContext.GetInstance().UserId;
                var approver = await _apiApproverService.GetApproverByUserAsync(userId);
                if (!approver.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.DatabaseIssue));
                else if (approver.Data == null)
                    return new ServiceEntityResponse<TimeoffStatisticsDto>(new TimeoffStatisticsDto());

                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var approvalPathSummaryResponse = await _apiApprovalPathService.GetPathSummaryByModuleAsync(moduleResponse.Data.Id);
                if (!approvalPathSummaryResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "info/module", moduleResponse.Data.Id));

                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/timeoffs/approval-statistics",
                        SerializeRequestPayload(new ApprovalPathSummaryListDto()
                        {
                            ApprovalPathSummaries = approvalPathSummaryResponse.Data
                        }));

                var statistics = await MapApiEntityResponseAsync<TimeoffStatisticsDto>(response.Content);
                var historyStatistics = await _apiApprovalHistoryService.GetApprovalStatisticsAsync(approver.Data.Id, ModuleCode.Timeoff);
                statistics.Data.Approvals = historyStatistics.Data.Approvals;
                statistics.Data.Rejections = historyStatistics.Data.Rejections;

                return statistics;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffStatisticsDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimeoffReportResponseDto>> GetTimeoffReportsAsync(
            DbRequest<TimeoffsCriteria> request)
        {
            try
            {
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .GetAsync(request.ToParameterQueryString($"/{ApiRoute}/reports"));

                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, $"{ ApiRoute }/reports"));

                return await MapApiCollectionResponseAsync<TimeoffReportResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffReportResponseDto>(exception.Message);
            }
        }

        private async Task<ApprovalPathSummaryListDto> GetApprovalPathSummariesAsync()
        {
            var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
            if (!moduleResponse.IsSuccessful)
            {
                throw new Exception(Resource.GetString(
                    CoreResource.RetrieveByIdError,
                    "modules",
                    ModuleCode.Timeoff));
            }

            var approvalPathSummaryResponse = await _apiApprovalPathService.GetPathSummaryByModuleAsync(
                moduleResponse.Data.Id);
            if (!approvalPathSummaryResponse.IsSuccessful)
            {
                throw new Exception(Resource.GetString(
                    CoreResource.RetrieveByIdError,
                    "info/module",
                    moduleResponse.Data.Id));
            }

            return new ApprovalPathSummaryListDto()
            {
                ApprovalPathSummaries = approvalPathSummaryResponse.Data
            };
        }

        private async Task UpdateTimeoffHistories(TimeoffDetailsDto timeoff)
        {
            var historyRequest = new DbRequest<ApprovalHistoriesCriteria>(new ApprovalHistoriesCriteria()
            {
                ModuleCode = ModuleCode.Timeoff,
                EntityId = timeoff.Id
            });

            var historyResponse = await _apiApprovalHistoryService.GetEntitiesAsync(historyRequest);
            if (historyResponse.IsSuccessful)
                timeoff.ApprovalHistories = historyResponse.Data;
        }
    }
}
