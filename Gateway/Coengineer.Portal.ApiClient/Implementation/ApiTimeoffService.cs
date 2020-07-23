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
        TimeoffUpdateDto>, IApiTimeoffService
    {
        private readonly ILogger<ApiTimeoffService> _logger;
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
            ILogger<ApiTimeoffService> logger) :
          base(httpClient, httpClientOptions, logger, apiConfig.TimeoffUrl, ApiConstants.ApiRouteTimeOffs)
        {
            _logger = logger;
            _apiModuleService = apiModuleService;
            _apiApproverService = apiApproverService;
            _apiApprovalPathService = apiApprovalPathService;
        }

        public override async Task<ServiceEntityResponse<TimeoffDetailsDto>> GetEntityAsync(Guid id, ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiEndpoint = $"/{ApiRoute}/{id}";
                var apiResponse = await ApiHttpClient(requester).GetAsync(apiEndpoint);
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));
                }
                return await MapApiEntityResponseAsync<TimeoffDetailsDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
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
        public async Task<ServiceEntityResponse<ApprovalPathDto>> GetTimeoffApprovalPathAsync()
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var user = UserContext.GetInstance();
                var requester = user.HasPermission(PermissionCode.TimeOffManage) ? ApiRequester.Admin : ApiRequester.Secured;
                var approversResponse = await _apiApprovalPathService.GetApprovalPathAsync(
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
                return MapApiErrorEntityResponse<ApprovalPathDto>(exception.Message);
            }
        }

        /// <summary>
        /// Gets the timeoff approval queue summary information
        /// </summary>
        /// <param name="request">Request payload to be obtained</param>
        public async Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffApprovalQueueSummaryAsync(DbRequest request)
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var approvalPathSummaryResponse = await _apiApproverService.GetApproverPathSummaryAsync(moduleResponse.Data.Id);
                if (!approvalPathSummaryResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "info/module", moduleResponse.Data.Id));
                if (approvalPathSummaryResponse.Data.Count() == 0)
                    return new ServiceCollectionResponse<TimeoffDetailsDto>();

                var timeoffResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(request.ToParameterQueryString("/timeoffs/approval-queue-summary"),
                        SerializeRequestPayload(new ApprovalPathSummaryListDto() {
                            ApprovalPathSummaries = approvalPathSummaryResponse.Data
                        }));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timeoffs"));

                return await MapApiCollectionResponseAsync<TimeoffDetailsDto>(timeoffResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Gets time off approval queue based on request payload
        /// </summary>
        /// <param name="request">Request payload to be obtained</param>
        public async Task<ServiceCollectionResponse<TimeoffDetailsDto>> GetTimeoffApprovalQueueAsync(DbRequest request)
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var approvalPathSummaryResponse = await _apiApproverService.GetApproverPathSummaryAsync(moduleResponse.Data.Id);
                if (!approvalPathSummaryResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "info/module", moduleResponse.Data.Id));
                if (approvalPathSummaryResponse.Data.Count() == 0)
                    return new ServiceCollectionResponse<TimeoffDetailsDto>();

                var timeoffResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(request.ToParameterQueryString("/timeoffs/approval-queue"),
                        SerializeRequestPayload(new ApprovalPathSummaryListDto() {
                            ApprovalPathSummaries = approvalPathSummaryResponse.Data
                        }));
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timeoffs"));

                var timeoffs = await MapApiCollectionResponseAsync<TimeoffDetailsDto>(timeoffResponse.Content);
                foreach (var timeoff in timeoffs.Data)
                {
                    timeoff.PendingApprover = approvalPathSummaryResponse.Data
                        .FirstOrDefault(pathSummary => pathSummary.UserIds.Contains(timeoff.UserId)).ApprovalOrderNumber == timeoff.ApprovalSequenceNumber ?
                            PendingApproverType.Mine : PendingApproverType.Unknown;
                }

                return timeoffs;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDetailsDto>(exception.Message);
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
                var approvalPathResponse = await _apiApprovalPathService.GetApprovalPathAsync(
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

                var statusUpdateDetailed = new TimeoffApproveDto()
                {
                    ApproverId = approvalPathItem.ApproverId,
                    ApproverSequenceNumber = approvalPathItem.ApprovalOrderNumber,
                    IsFinalApprover = !approvalPathResponse.Data.ApprovalPathItems
                        .Any(pathItem => pathItem.ApprovalOrderNumber == approvalPathItem.ApprovalOrderNumber + 1),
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
                var approvalPathResponse = await _apiApprovalPathService.GetApprovalPathAsync(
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
        /// Gets the timeoff duration based on date range
        /// </summary>
        /// <param name="userId">User id of the user to be obtained</param>
        /// <param name="dateFrom">Start date of record to be obtained</param>
        /// <param name="dateTo">End date of record to be obtained</param>
        public async Task<ServiceEntityResponse<decimal>> GetTimeoffDurationByDateRange(Guid userId, string dateFrom, string dateTo)
        {
            try
            {
                var timeoffResponse = await ApiHttpClient(ApiRequester.Admin)
                    .GetAsync($"/timeoffs/duration?userId={userId}&dateFrom={dateFrom}&dateTo={dateTo}");
                if (!timeoffResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.DatabaseIssue));

                return await MapApiEntityResponseAsync<decimal>(timeoffResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<decimal>(exception.Message);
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
                var approver = await _apiApproverService.GetApproverAsync(userId);
                if (!approver.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.DatabaseIssue));
                else if (approver.Data == null)
                    return new ServiceEntityResponse<TimeoffStatisticsDto>(new TimeoffStatisticsDto());

                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var approvalPathSummaryResponse = await _apiApproverService.GetApproverPathSummaryAsync(moduleResponse.Data.Id);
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
    }
}
