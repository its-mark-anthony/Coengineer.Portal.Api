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
    public class ApiTimesheetService : ApiClientBase, IApiTimesheetService
    {
        private readonly ILogger<ApiTimesheetService> _logger;
        private readonly IApiProjectService _projectService;
        private readonly IApiModuleService _apiModuleService;
        private readonly IApiApproverService _apiApproverService;
        private readonly IApiApprovalPathService _apiApprovalPathService;
        private readonly IApiApprovalHistoryService _apiApprovalHistoryService;
        private readonly IApiUserService _apiUserService;

        public ApiTimesheetService(
            HttpClient httpClient,
            IHttpClientOptions httpClientOptions,
            IApiClientConfig apiConfig,
            ILogger<ApiTimesheetService> logger,
            IApiProjectService projectService,
            IApiModuleService apiModuleService,
            IApiApproverService apiApproverService,
            IApiApprovalPathService apiApprovalPathService,
            IApiApprovalHistoryService apiApprovalHistoryService,
            IApiUserService apiUserService) :
          base(httpClient, httpClientOptions, apiConfig.TimesheetUrl, ApiConstants.ApiRouteTimesheets)
        {
            _logger = logger;
            _projectService = projectService;
            _apiModuleService = apiModuleService;
            _apiApproverService = apiApproverService;
            _apiApprovalPathService = apiApprovalPathService;
            _apiApprovalHistoryService = apiApprovalHistoryService;
            _apiUserService = apiUserService;
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetAsync(Guid id)
        {
            try
            {
                var requester = UserContext.GetInstance().HasPermission(PermissionCode.TimesheetManage) ?
                        ApiRequester.Admin : ApiRequester.Secured;
                var apiTimesheetResponse = await ApiHttpClient(requester).GetAsync($"/timesheets/{id}");
                if (!apiTimesheetResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timesheets", id));

                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDetailsDto>(
                    apiTimesheetResponse.Content);
                if (timesheetResponse.Data != null)
                    await UpdateTimesheeetHistories(timesheetResponse.Data);

                return await MapTaskToTimesheetDailiesAsync(timesheetResponse);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheetByDateAsync(string date)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync($"/timesheets/week-range/{date}");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByRangeError, date));

                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
                if (timesheetResponse.Data != null)
                    await UpdateTimesheeetHistories(timesheetResponse.Data);
                else
                    return await MapTaskToTimesheetDailiesAsync(timesheetResponse);

                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timesheet);
                if (!moduleResponse.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveByIdError,
                        "modules",
                        ModuleCode.Timesheet));
                }

                var approvalPathResponse = await _apiApprovalPathService.GetUserApprovalPathAsync(
                    timesheetResponse.Data.UserId,
                    moduleResponse.Data.Id);
                if (!approvalPathResponse.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveByIdError,
                        "user approval path",
                        timesheetResponse.Data.UserId));
                }

                var approvalPath = approvalPathResponse.Data.ApprovalPathItems
                    .FirstOrDefault(pathItem => pathItem.ApprovalOrderNumber == timesheetResponse.Data.ApprovalSequenceNumber);
                if (approvalPath != null)
                {
                    timesheetResponse.Data.PendingApproverId = approvalPath.Approver.Id;
                    timesheetResponse.Data.PendingApproverName = approvalPath.Approver.User.FullName;
                }

                return await MapTaskToTimesheetDailiesAsync(timesheetResponse);
            }
            catch(Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheetsAsync(
            DbRequest<TimesheetsCriteria> request,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var apiResponse = await ApiHttpClient(requester).GetAsync(
                    request.ToParameterQueryString("/timesheets"));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timesheets"));

                return await MapApiCollectionResponseAsync<TimesheetDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto payload)
        {
            try
            {
                ValidateTimesheetEntities(payload);
                var requester = UserContext.GetInstance().HasPermission(PermissionCode.TimesheetManage)
                        ? ApiRequester.Admin : ApiRequester.Secured;
                var apiResponse = await ApiHttpClient(requester).PostAsync(
                    $"/timesheets/save",
                    SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.SaveEntityError));

                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
                if (timesheetResponse.Data != null)
                    await UpdateTimesheeetHistories(timesheetResponse.Data);

                return timesheetResponse;
            }
            catch (Exception exception)
            {
                var errorMessage = exception.InnerException == null
                    ? exception.Message : exception.InnerException.Message;
                _logger.LogError(errorMessage);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(errorMessage);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> SubmitTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto payload)
        {
            try
            {
                var requester = UserContext.GetInstance().HasPermission(PermissionCode.TimesheetManage)
                        ? ApiRequester.Admin : ApiRequester.Secured;
                var apiResponse = await ApiHttpClient(requester).PostAsync(
                    $"/timesheets/{ id }/submit",
                    SerializeRequestPayload(payload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.SubmitEntityError));

                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
                if (timesheetResponse.Data != null)
                    await UpdateTimesheeetHistories(timesheetResponse.Data);

                return timesheetResponse;
            }
            catch (Exception exception)
            {
                var errorMessage = exception.InnerException == null
                    ? exception.Message : exception.InnerException.Message;
                _logger.LogError(errorMessage);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(errorMessage);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> ReopenTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto reopenPayload)
        {
            try
            {
                var requester = UserContext.GetInstance().HasPermission(PermissionCode.TimesheetManage)
                        ? ApiRequester.Admin : ApiRequester.Secured;
                var apiResponse = await ApiHttpClient(requester).PostAsync(
                    $"/timesheets/{ id }/reopen",
                    SerializeRequestPayload(reopenPayload));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.ReopenEntityError, "timesheets", id));

                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
                if (timesheetResponse.Data != null)
                    await UpdateTimesheeetHistories(timesheetResponse.Data);

                return timesheetResponse;
            }
            catch (Exception exception)
            {
                var errorMessage = exception.InnerException == null
                    ? exception.Message : exception.InnerException.Message;
                _logger.LogError(errorMessage);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(errorMessage);
            }
        }

        public async Task<ServiceEntityResponse<ApprovalPathDetailsDto>> GetTimesheetApprovalPathAsync()
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timesheet);
                if (!moduleResponse.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveByIdError,
                        "modules",
                        ModuleCode.Timesheet));
                }
                
                var user = UserContext.GetInstance();
                var requester = user.HasPermission(PermissionCode.TimesheetManage)
                    ? ApiRequester.Admin : ApiRequester.Secured;
                var approversResponse = await _apiUserService.GetUserModuleApprovalPathAsync(
                    user.UserId,
                    moduleResponse.Data.Id,
                    requester);
                if (!approversResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError,
                        $"approvers/user={ user.UserId }&moduleId={ moduleResponse.Data.Id }"));

                return approversResponse;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<ApprovalPathDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetTimesheetApprovalQueueSummaryAsync(
            DbRequest<TimesheetsCriteria> request)
        {
            try
            {
                var approvalPathSumaries = await GetApprovalPathSummariesAsync();
                if (approvalPathSumaries.ApprovalPathSummaries.IsNullOrEmpty())
                    return new ServiceCollectionResponse<TimesheetApprovalQueueDto>();

                var timesheetResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(request.ToParameterQueryString("/timesheets/approval-queue-summary"), 
                        SerializeRequestPayload(approvalPathSumaries));
                if (!timesheetResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timesheets"));

                var timesheets = await MapApiCollectionResponseAsync<TimesheetApprovalQueueDto>(
                    timesheetResponse.Content);
                if (timesheets.Data.IsNullOrEmpty()) return timesheets;

                return timesheets;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetApprovalQueueDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetTimesheetApprovalQueueAsync(
            DbRequest<TimesheetsCriteria> request)
        {
            try
            {
                var approvalPathSumaries = await GetApprovalPathSummariesAsync();
                if (approvalPathSumaries.ApprovalPathSummaries.IsNullOrEmpty())
                    return new ServiceCollectionResponse<TimesheetApprovalQueueDto>();

                var timesheetResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(request.ToParameterQueryString("/timesheets/approval-queue"),
                        SerializeRequestPayload(approvalPathSumaries));
                if (!timesheetResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timesheets"));

                var timesheets = await MapApiCollectionResponseAsync<TimesheetApprovalQueueDto>(
                    timesheetResponse.Content);
                if (timesheets.Data.IsNullOrEmpty()) return timesheets;

                var userCriteria = new UsersCriteria()
                {
                    Ids = timesheets.Data.Select(timesheet => timesheet.UserId).Distinct()
                };
                var users = await _apiUserService.GetEntitiesAsync(
                    new DbRequest<UsersCriteria>(userCriteria), ApiRequester.Admin);

                var histories = await _apiApprovalHistoryService.GetLatestApprovalHistoriesAsync(
                    timesheets.Data.Select(timesheet => timesheet.Id));
                foreach (var timesheet in timesheets.Data)
                {
                    var user = users.Data.FirstOrDefault(userData => userData.Id == timesheet.UserId);
                    if (user != null)
                        timesheet.UserFullName = user.FullName;

                    var latestHistory = histories.Data.Where(history => history.EntityId == timesheet.Id);
                    if (latestHistory == null)
                        continue;

                    var lastProcessor = ApprovalUtility.GetLastProcessor(latestHistory,
                        timesheet.UserId,
                        approvalPathSumaries.ApprovalPathSummaries);
                    if (lastProcessor != null)
                    {
                        timesheet.ProcessedById = lastProcessor.Id;
                        timesheet.ProcessedBy = lastProcessor.Name;
                    }
                }

                return timesheets;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetApprovalQueueDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetOverdueDto>> GetTimesheetOverdueAsync(
            DbRequest<TimesheetsCriteria> request)
        {
            try
            {
                var approvalPathSumaries = await GetApprovalPathSummariesAsync();
                approvalPathSumaries.ApprovalPathSummaries = approvalPathSumaries
                    .ApprovalPathSummaries.Where(summary => summary.ApprovalOrderNumber == 1);
                if (approvalPathSumaries.ApprovalPathSummaries.IsNullOrEmpty())
                    return new ServiceCollectionResponse<TimesheetOverdueDto>();

                var timesheetResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(request.ToParameterQueryString("/timesheets/overdue"),
                        SerializeRequestPayload(approvalPathSumaries));
                if (!timesheetResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timesheets"));

                var timesheets = await MapApiCollectionResponseAsync<TimesheetOverdueDto>(
                    timesheetResponse.Content);
                if (timesheets.Data.IsNullOrEmpty()) return timesheets;

                var userCriteria = new UsersCriteria()
                {
                    Ids = timesheets.Data.Select(timesheet => timesheet.UserId).Distinct()
                };
                var users = await _apiUserService.GetEntitiesAsync(
                    new DbRequest<UsersCriteria>(userCriteria), ApiRequester.Admin);

                foreach (var timesheet in timesheets.Data)
                {
                    var user = users.Data.FirstOrDefault(userData => userData.Id == timesheet.UserId);
                    if (user != null)
                        timesheet.UserFullName = user.FullName;
                }

                return timesheets;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetOverdueDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> ApproveTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto approveInfo)
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timesheet);
                if (!moduleResponse.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveByIdError,
                        "modules",
                        ModuleCode.Timesheet));
                }

                var timesheetByIdResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/timesheets/{id}");
                if (!timesheetByIdResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timesheets", id));

                var timesheet = await MapApiEntityResponseAsync<TimesheetDetailsDto>(timesheetByIdResponse.Content);
                var approvalPathResponse = await _apiUserService.GetUserModuleApprovalPathAsync(
                    timesheet.Data.UserId,
                    moduleResponse.Data.Id,
                    ApiRequester.Admin);
                if (!approvalPathResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError,
                        $"approvers/user={ timesheet.Data.UserId }&moduleId={ moduleResponse.Data.Id }"));

                var currentUserId = UserContext.GetInstance().UserId;
                var approvalPathItem = approvalPathResponse.Data.ApprovalPathItems
                    .FirstOrDefault(pathItem => pathItem.Approver.UserId == currentUserId);
                if (approvalPathItem == null)
                {
                    return MapApiUnprocessableEntityResponse<TimesheetDetailsDto>(
                        Resource.GetString(CoreResource.RequestUnauthorized));
                }

                var lastSequence = approvalPathResponse.Data.ApprovalPathItems.Max(pathItem => pathItem.ApprovalOrderNumber);
                var approverType = ApproverType.Normal;
                if (lastSequence == timesheet.Data.ApprovalSequenceNumber)
                    approverType = ApproverType.Final;
                else if (approvalPathItem.ApprovalOrderNumber > timesheet.Data.ApprovalSequenceNumber)
                    approverType = ApproverType.Bypass;

                var statusUpdateDetailed = new TimesheetApproveDto()
                {
                    ApproverId = approvalPathItem.ApproverId,
                    ApproverSequenceNumber = approvalPathItem.ApprovalOrderNumber,
                    ApproverType = approverType,
                    StatusUpdate = approveInfo
                };

                var timesheetResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync($"/timesheets/{ id }/approve",
                    SerializeRequestPayload(statusUpdateDetailed));
                if (!timesheetResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.ApproveEntityError, "timesheets", id));

                var timesheetRetrieved = await MapApiEntityResponseAsync<TimesheetDetailsDto>(timesheetResponse.Content);
                if (timesheetRetrieved.Data != null)
                    await UpdateTimesheeetHistories(timesheetRetrieved.Data);

                return timesheetRetrieved;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> RejectTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto rejectInfo)
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timesheet);
                if (!moduleResponse.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveByIdError,
                        "modules",
                        ModuleCode.Timesheet));
                }

                var timesheetByIdResponse = await ApiHttpClient(ApiRequester.Admin).GetAsync($"/timesheets/{id}");
                if (!timesheetByIdResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timesheets", id));

                var timesheet = await MapApiEntityResponseAsync<TimesheetDetailsDto>(timesheetByIdResponse.Content);
                var approvalPathResponse = await _apiUserService.GetUserModuleApprovalPathAsync(
                    timesheet.Data.UserId,
                    moduleResponse.Data.Id,
                    ApiRequester.Admin);
                if (!approvalPathResponse.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAnyError,
                        $"approvers/user={ timesheet.Data.UserId }&moduleId={ moduleResponse.Data.Id }"));

                var currentUserId = UserContext.GetInstance().UserId;
                var approvalPathItem = approvalPathResponse.Data.ApprovalPathItems
                    .FirstOrDefault(pathItem => pathItem.Approver.UserId == currentUserId);
                if (approvalPathItem == null)
                {
                    return MapApiUnprocessableEntityResponse<TimesheetDetailsDto>(
                        Resource.GetString(CoreResource.RequestUnauthorized));
                }

                var statusUpdateDetailed = new TimesheetRejectDto()
                {
                    ApproverId = approvalPathItem.ApproverId,
                    ApproverSequenceNumber = approvalPathItem.ApprovalOrderNumber,
                    StatusUpdate = rejectInfo
                };

                var timesheetResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync($"/timesheets/{ id }/reject",
                    SerializeRequestPayload(statusUpdateDetailed));
                if (!timesheetResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RejectEntityError, "timesheets", id));

                var timesheetRetrieved = await MapApiEntityResponseAsync<TimesheetDetailsDto>(timesheetResponse.Content);
                if (timesheetRetrieved.Data != null)
                    await UpdateTimesheeetHistories(timesheetRetrieved.Data);

                return timesheetRetrieved;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        /// <summary>
        /// Gets the approver's timesheet statistics based on the provided query
        /// </summary>
        public async Task<ServiceEntityResponse<TimesheetStatisticsDto>> GetApprovalStatisticsAsync()
        {
            try
            {
                var userId = UserContext.GetInstance().UserId;
                var approver = await _apiApproverService.GetApproverByUserAsync(userId);
                if (!approver.IsSuccessful)
                    throw new Exception(Resource.GetString(CoreResource.DatabaseIssue));
                else if (approver.Data == null)
                    return new ServiceEntityResponse<TimesheetStatisticsDto>(new TimesheetStatisticsDto());

                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timesheet);
                if (!moduleResponse.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveByIdError,
                        "modules",
                        ModuleCode.Timesheet));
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

                var response = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/timesheets/approval-statistics",
                        SerializeRequestPayload(new ApprovalPathSummaryListDto()
                        {
                            ApprovalPathSummaries = approvalPathSummaryResponse.Data
                        }));

                var statistics = await MapApiEntityResponseAsync<TimesheetStatisticsDto>(response.Content);
                var historyStatistics = await _apiApprovalHistoryService.GetApprovalStatisticsAsync(approver.Data.Id, ModuleCode.Timesheet);
                statistics.Data.Approvals = historyStatistics.Data.Approvals;
                statistics.Data.Rejections = historyStatistics.Data.Rejections;

                return statistics;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetStatisticsDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetReportResponseDto>> GetTimesheetReportsAsync(TimesheetsCriteria criteria)
        {
            try
            {
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync(
                    $"/{ApiRoute}/search-reports",
                    SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveAllError,
                        $"{ ApiRoute }/search-reports"));
                }

                return await MapApiCollectionResponseAsync<TimesheetReportResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetReportResponseDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetUserTimesheetWeekRangeAsync(
            Guid userId,
            string date)
        {
            try
            {
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .GetAsync($"/timesheets/week-range/{date}/users/{userId}");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByRangeError, date));

                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
                if (timesheetResponse.Data != null)
                    await UpdateTimesheeetHistories(timesheetResponse.Data);
                else
                    return await MapTaskToTimesheetDailiesAsync(timesheetResponse);

                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timesheet);
                if (!moduleResponse.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveByIdError,
                        "modules",
                        ModuleCode.Timesheet));
                }

                var approvalPathResponse = await _apiApprovalPathService.GetUserApprovalPathAsync(
                    timesheetResponse.Data.UserId,
                    moduleResponse.Data.Id);
                if (!approvalPathResponse.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveByIdError,
                        "user approval path",
                        timesheetResponse.Data.UserId));
                }

                var approvalPath = approvalPathResponse.Data.ApprovalPathItems
                    .FirstOrDefault(pathItem => pathItem.ApprovalOrderNumber == timesheetResponse.Data.ApprovalSequenceNumber);
                if (approvalPath != null)
                {
                    timesheetResponse.Data.PendingApproverId = approvalPath.Approver.Id;
                    timesheetResponse.Data.PendingApproverName = approvalPath.Approver.User.FullName;
                }

                return await MapTaskToTimesheetDailiesAsync(timesheetResponse);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        private async Task<ServiceEntityResponse<TimesheetDetailsDto>> MapTaskToTimesheetDailiesAsync(
            ServiceEntityResponse<TimesheetDetailsDto> timesheetResponse)
        {
            var tasksIds = (timesheetResponse.Data != null && timesheetResponse.Data.TimesheetDailies != null) ?
                            timesheetResponse.Data.TimesheetDailies
                                .Select(daily => daily.TimesheetEntries.Select(entry => entry.TaskId))
                                .SelectMany(taskGroup => taskGroup)
                                .Distinct() : new List<Guid>();
            if (tasksIds.Count() == 0)
                return timesheetResponse;

            var taskCriteria = new TasksCriteria() { Ids = tasksIds };
            var taskResponse = await _projectService.GetAllTasksAsync(new DbRequest<TasksCriteria>(taskCriteria));
            timesheetResponse.Data.TimesheetDailies = timesheetResponse.Data.TimesheetDailies.Select(daily =>
            {
                daily.TimesheetEntries = daily.TimesheetEntries.Select(entry =>
                {
                    entry.Task = taskResponse.Data.FirstOrDefault(task => task.Id == entry.TaskId);
                    return entry;
                });
                return daily;
            });

            return timesheetResponse;
        }

        private void ValidateTimesheetEntities(TimesheetSaveDto payload)
        {
            if (payload.TimesheetDailies.IsNullOrEmpty()) { return; }

            foreach (var timesheetDaily in payload.TimesheetDailies)
            {
                if (timesheetDaily.TimesheetEntries.IsNullOrEmpty())
                {
                    timesheetDaily.TimesheetEntries = new List<TimesheetSaveEntryDto>();
                    continue;
                }

                foreach (var timesheetEntry in timesheetDaily.TimesheetEntries)
                {
                    if (timesheetEntry.TimeIn == timesheetEntry.TimeOut)
                        throw new Exception(Resource.GetString(TimesheetResource.TimesheetEntryZeroDuration));
                }
            }
        }

        private async Task<ApprovalPathSummaryListDto> GetApprovalPathSummariesAsync()
        {
            var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timesheet);
            if (!moduleResponse.IsSuccessful)
            {
                throw new Exception(Resource.GetString(
                    CoreResource.RetrieveByIdError,
                    "modules",
                    ModuleCode.Timesheet));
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

        private async Task UpdateTimesheeetHistories(TimesheetDetailsDto timesheet)
        {
            var historyRequest = new DbRequest<ApprovalHistoriesCriteria>(new ApprovalHistoriesCriteria()
            {
                ModuleCode = ModuleCode.Timesheet,
                EntityId = timesheet.Id
            });

            var historyResponse = await _apiApprovalHistoryService.GetEntitiesAsync(historyRequest);
            if (historyResponse.IsSuccessful)
                timesheet.ApprovalHistories = historyResponse.Data;
        }
    }
}
