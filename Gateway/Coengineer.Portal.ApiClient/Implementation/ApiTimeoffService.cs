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

        public ApiTimeoffService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            IApiModuleService apiModuleService,
            IApiApproverService apiApproverService,
            IApiApprovalPathService apiApprovalPathService,
            IApiUserService apiUserService,
            ILogger<ApiTimeoffService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.TimeoffUrl, ApiConstants.ApiRouteTimeOffs)
        {
            _logger = logger;
            _apiUserService = apiUserService;
            _apiModuleService = apiModuleService;
            _apiApproverService = apiApproverService;
            _apiApprovalPathService = apiApprovalPathService;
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

                return await MapApiEntityResponseAsync<TimeoffDetailsDto>(apiResponse.Content);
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
            DbRequest<TimeoffApprovalQueuesCriteria> request)
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var approvalPathSummaryResponse = await _apiApprovalPathService.GetPathSummaryByModuleAsync(moduleResponse.Data.Id);
                if (!approvalPathSummaryResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "info/module", moduleResponse.Data.Id));
                if (approvalPathSummaryResponse.Data.IsNullOrEmpty())
                    return new ServiceCollectionResponse<TimeoffApprovalQueueDto>();

                var timeoffResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(request.ToParameterQueryString("/timeoffs/approval-queue-summary"),
                        SerializeRequestPayload(new ApprovalPathSummaryListDto() {
                            ApprovalPathSummaries = approvalPathSummaryResponse.Data
                        }));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timeoffs"));

                var timeoffs = await MapApiCollectionResponseAsync<TimeoffApprovalQueueDto>(timeoffResponse.Content);
                if (timeoffs.Data.IsNullOrEmpty()) return timeoffs;

                var usersBuilder = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.OrOperator);
                foreach (var timeoff in timeoffs.Data)
                {
                    usersBuilder.SetProperty(nameof(UserDto.Id), timeoff.UserId);
                }

                var users = await _apiUserService.GetEntitiesAsync(
                    new DbRequest<UsersCriteria>(usersBuilder.BuildExpressionQuery(), pageSize: int.MaxValue),
                    ApiRequester.Admin);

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
            DbRequest<TimeoffApprovalQueuesCriteria> request)
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var approvalPathSummaryResponse = await _apiApprovalPathService.GetPathSummaryByModuleAsync(moduleResponse.Data.Id);
                if (!approvalPathSummaryResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "info/module", moduleResponse.Data.Id));
                if (approvalPathSummaryResponse.Data.IsNullOrEmpty())
                    return new ServiceCollectionResponse<TimeoffApprovalQueueDto>();

                var timeoffResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(request.ToParameterQueryString("/timeoffs/approval-queue"),
                        SerializeRequestPayload(new ApprovalPathSummaryListDto() {
                            ApprovalPathSummaries = approvalPathSummaryResponse.Data
                        }));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timeoffs"));

                var timeoffs = await MapApiCollectionResponseAsync<TimeoffApprovalQueueDto>(timeoffResponse.Content);
                if (timeoffs.Data.IsNullOrEmpty()) return timeoffs;

                var usersBuilder = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.OrOperator);
                foreach (var timeoff in timeoffs.Data)
                {
                    usersBuilder.SetProperty(nameof(UserDto.Id), timeoff.UserId);
                }

                var users = await _apiUserService.GetEntitiesAsync(
                    new DbRequest<UsersCriteria>(usersBuilder.BuildExpressionQuery(), pageSize: int.MaxValue),
                    ApiRequester.Admin);

                foreach (var timeoff in timeoffs.Data)
                {
                    var user = users.Data.FirstOrDefault(userData => userData.Id == timeoff.UserId);
                    if (user != null) timeoff.UserFullName = user.FullName;

                    timeoff.PendingApprover = approvalPathSummaryResponse.Data
                        .FirstOrDefault(pathSummary => pathSummary.UserIds.Contains(timeoff.UserId)).ApprovalOrderNumber == timeoff.ApprovalSequenceNumber ?
                            PendingApproverType.Mine : PendingApproverType.Unknown;

                    timeoff.ApproverName = ApprovalUtility.GetNextApproverName(
                        timeoff.ApprovalSequenceNumber,
                        timeoff.UserId,
                        approvalPathSummaryResponse.Data);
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
                    return MapApiUnprocessableEntityResponse<TimeoffDetailsDto>(Resource.GetString(CoreResource.RequestUnauthorized));

                var approverType = ApproverType.Normal;
                if (!approvalPathResponse.Data.ApprovalPathItems
                    .Any(pathItem => pathItem.ApprovalOrderNumber == approvalPathItem.ApprovalOrderNumber + 1))
                {
                    approverType = ApproverType.Final;
                }
                else if (approvalPathItem.ApprovalOrderNumber > timeoff.Data.ApprovalSequenceNumber)
                {
                    approverType = ApproverType.Bypass;
                }

                var statusUpdateDetailed = new TimeoffApproveDto()
                {
                    ApproverId = approvalPathItem.ApproverId,
                    ApproverSequenceNumber = approvalPathItem.ApprovalOrderNumber,
                    ApproverType = approverType,
                    StatusUpdate = approveInfo
                };

                var timeoffResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync($"/timeoffs/{ id }/approve",
                    SerializeRequestPayload(statusUpdateDetailed));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.ApproveEntityError, "timeoffs", id));

                return await MapApiEntityResponseAsync<TimeoffDetailsDto>(timeoffResponse.Content);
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

                return await MapApiEntityResponseAsync<TimeoffDetailsDto>(timeoffResponse.Content);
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
        public async Task<ServiceEntityResponse<TimeoffStatisticsDto>> GetApprovalStatisticsAsync(string query)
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
                    .PostAsync($"/timeoffs/approval-statistics?approverId={ approver.Data.Id }&query={ query }",
                        SerializeRequestPayload(new ApprovalPathSummaryListDto()
                        {
                            ApprovalPathSummaries = approvalPathSummaryResponse.Data
                        }));

                return await MapApiEntityResponseAsync<TimeoffStatisticsDto>(response.Content);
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
    }
}
