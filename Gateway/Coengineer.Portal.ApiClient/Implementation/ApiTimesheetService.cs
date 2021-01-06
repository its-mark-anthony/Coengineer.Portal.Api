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
        private readonly IApiTimeoffService _apiTimeoffService;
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
            IApiTimeoffService apiTimeoffService,
            IApiUserService apiUserService) :
          base(httpClient, httpClientOptions, apiConfig.TimesheetUrl, ApiConstants.ApiRouteTimesheets)
        {
            _logger = logger;
            _projectService = projectService;
            _apiModuleService = apiModuleService;
            _apiApproverService = apiApproverService;
            _apiApprovalPathService = apiApprovalPathService;
            _apiTimeoffService = apiTimeoffService;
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

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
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

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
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

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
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
            DbRequest<TimesheetApprovalQueueCriteria> request)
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

                var approvalPathSummaryResponse = await _apiApprovalPathService.GetPathSummaryByModuleAsync(
                    moduleResponse.Data.Id);
                if (!approvalPathSummaryResponse.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveByIdError,
                        "info/module",
                        moduleResponse.Data.Id));
                }

                if (approvalPathSummaryResponse.Data.IsNullOrEmpty())
                    return new ServiceCollectionResponse<TimesheetApprovalQueueDto>();

                var timesheetResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(request.ToParameterQueryString("/timesheets/approval-queue-summary"), 
                        SerializeRequestPayload(new ApprovalPathSummaryListDto() {
                            ApprovalPathSummaries = approvalPathSummaryResponse.Data
                        }));
                if (!timesheetResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timesheets"));

                var timesheets = await MapApiCollectionResponseAsync<TimesheetApprovalQueueDto>(
                    timesheetResponse.Content);
                if (timesheets.Data.IsNullOrEmpty()) return timesheets;

                var minMaxDates = NodatimeUtility.GetMinMaxFromEntities(timesheets.Data,
                    nameof(TimesheetDetailsDto.DateFrom),
                    nameof(TimesheetDetailsDto.DateTo));

                var builder = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.DateRangeOperator)
                    .SetProperty(nameof(TimesheetDto.DateFrom), minMaxDates.MinDate)
                    .SetProperty(nameof(TimesheetDto.DateTo), minMaxDates.MaxDate)
                    .AddOperator(ExpressionConstants.OrOperator);

                foreach (var timesheet in timesheets.Data)
                {
                    builder.SetProperty(nameof(TimesheetApprovalQueueDto.UserId), timesheet.Id);
                }

                var dbRequest = new DbRequest<TimeoffsCriteria>(builder.BuildExpressionQuery());
                var timeoffs = await _apiTimeoffService.GetEntitiesAsync(dbRequest, ApiRequester.Admin);

                foreach (var timesheet in timesheets.Data)
                {
                    var userTimeoffs = timeoffs.Data
                        .Where(timeoff => (timeoff.UserId == timesheet.UserId
                            && ((timeoff.DateFrom >= timesheet.DateFrom && timeoff.DateFrom <= timesheet.DateTo)
                            || (timeoff.DateTo >= timesheet.DateFrom && timeoff.DateTo <= timesheet.DateTo))));
                    var exactTimeoffs = userTimeoffs
                        .Where(timeoff => (timeoff.DateFrom >= timesheet.DateFrom && timeoff.DateFrom <= timesheet.DateTo)
                            && (timeoff.DateTo >= timesheet.DateFrom && timeoff.DateTo <= timesheet.DateTo));

                    var duration = 0m;
                    foreach (var userTimeoff in userTimeoffs)
                    {
                        if (exactTimeoffs.Contains(userTimeoff))
                        {
                            duration += NodatimeUtility.GetBusinessDays(userTimeoff.DateFrom, userTimeoff.DateTo)
                                * (userTimeoff.Range == DayType.FullDay ? ApiConstants.FullDayHours :
                                    userTimeoff.Range == DayType.HalfDay ? ApiConstants.HalfDayHours : 0);
                        }
                        else
                        {
                            duration += NodatimeUtility.GetDateRangeDifference(
                                timesheet.DateFrom, timesheet.DateTo, userTimeoff.DateFrom, userTimeoff.DateTo)
                                * (userTimeoff.Range == DayType.FullDay ? ApiConstants.FullDayHours :
                                    userTimeoff.Range == DayType.HalfDay ? ApiConstants.HalfDayHours : 0);
                        }
                    }

                    timesheet.TimeoffDuration = duration;
                }

                return timesheets;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetApprovalQueueDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetApprovalQueueDto>> GetTimesheetApprovalQueueAsync(
            DbRequest<TimesheetApprovalQueueCriteria> request)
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

                var approvalPathSummaryResponse = await _apiApprovalPathService.GetPathSummaryByModuleAsync(
                    moduleResponse.Data.Id);
                if (!approvalPathSummaryResponse.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveByIdError,
                        "info/module",
                        moduleResponse.Data.Id));
                }

                if (approvalPathSummaryResponse.Data.IsNullOrEmpty())
                    return new ServiceCollectionResponse<TimesheetApprovalQueueDto>();

                var timesheetResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync(request.ToParameterQueryString("/timesheets/approval-queue"),
                        SerializeRequestPayload(new ApprovalPathSummaryListDto() {
                            ApprovalPathSummaries = approvalPathSummaryResponse.Data
                        }));
                if (!timesheetResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timesheets"));

                var timesheets = await MapApiCollectionResponseAsync<TimesheetApprovalQueueDto>(
                    timesheetResponse.Content);
                if (timesheets.Data.IsNullOrEmpty()) return timesheets;

                var minMaxDates = NodatimeUtility.GetMinMaxFromEntities(timesheets.Data,
                    nameof(TimesheetDetailsDto.DateFrom),
                    nameof(TimesheetDetailsDto.DateTo));
                var builder = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.DateRangeOperator)
                    .SetProperty(nameof(TimesheetDto.DateFrom), minMaxDates.MinDate)
                    .SetProperty(nameof(TimesheetDto.DateTo), minMaxDates.MaxDate)
                    .AddOperator(ExpressionConstants.OrOperator);
                var usersBuilder = new ExpressionQueryBuilder()
                    .AddOperator(ExpressionConstants.OrOperator);
                foreach (var timesheet in timesheets.Data)
                {
                    builder.SetProperty(nameof(TimesheetApprovalQueueDto.UserId), timesheet.UserId);
                    usersBuilder.SetProperty(nameof(UserDto.Id), timesheet.UserId);
                }

                var timeoffs = await _apiTimeoffService.GetEntitiesAsync(
                    new DbRequest<TimeoffsCriteria>(builder.BuildExpressionQuery()),
                    ApiRequester.Admin);
                var users = await _apiUserService.GetEntitiesAsync(
                    new DbRequest<UsersCriteria>(usersBuilder.BuildExpressionQuery()),
                    ApiRequester.Admin);

                foreach (var timesheet in timesheets.Data)
                {
                    var userTimeoffs = timeoffs.Data
                        .Where(timeoff => (timeoff.UserId == timesheet.UserId
                            && ((timeoff.DateFrom >= timesheet.DateFrom && timeoff.DateFrom <= timesheet.DateTo)
                            || (timeoff.DateTo >= timesheet.DateFrom && timeoff.DateTo <= timesheet.DateTo))));
                    var exactTimeoffs = userTimeoffs
                        .Where(timeoff => (timeoff.DateFrom >= timesheet.DateFrom
                                && timeoff.DateFrom <= timesheet.DateTo)
                            && (timeoff.DateTo >= timesheet.DateFrom && timeoff.DateTo <= timesheet.DateTo));

                    var duration = 0m;
                    foreach (var userTimeoff in userTimeoffs)
                    {
                        if (exactTimeoffs.Contains(userTimeoff))
                        {
                            duration += NodatimeUtility.GetBusinessDays(userTimeoff.DateFrom, userTimeoff.DateTo)
                                * (userTimeoff.Range == DayType.FullDay ? ApiConstants.FullDayHours :
                                    userTimeoff.Range == DayType.HalfDay ? ApiConstants.HalfDayHours : 0);
                        }
                        else {
                            duration += NodatimeUtility.GetDateRangeDifference(
                                timesheet.DateFrom, timesheet.DateTo, userTimeoff.DateFrom, userTimeoff.DateTo)
                                * (userTimeoff.Range == DayType.FullDay ? ApiConstants.FullDayHours :
                                    userTimeoff.Range == DayType.HalfDay ? ApiConstants.HalfDayHours : 0);
                        }
                    }

                    var user = users.Data.FirstOrDefault(userData => userData.Id == timesheet.UserId);
                    if (user != null)
                        timesheet.UserFullName = user.FullName;

                    timesheet.TimeoffDuration = duration;
                    timesheet.PendingApprover = approvalPathSummaryResponse.Data
                        .FirstOrDefault(pathSummary =>
                            pathSummary.UserIds
                                .Contains(timesheet.UserId)).ApprovalOrderNumber == timesheet.ApprovalSequenceNumber ?
                                    PendingApproverType.Mine : PendingApproverType.Unknown;
                    timesheet.ApproverName = ApprovalUtility.GetNextApproverName(
                        timesheet.ApprovalSequenceNumber,
                        timesheet.UserId,
                        approvalPathSummaryResponse.Data);
                }

                return timesheets;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetApprovalQueueDto>(exception.Message);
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

                var approverType = ApproverType.Normal;
                if (!approvalPathResponse.Data.ApprovalPathItems
                    .Any(pathItem => pathItem.ApprovalOrderNumber == approvalPathItem.ApprovalOrderNumber + 1))
                {
                    approverType = ApproverType.Final;
                }
                else if(approvalPathItem.ApprovalOrderNumber > timesheet.Data.ApprovalSequenceNumber)
                {
                    approverType = ApproverType.Bypass;
                }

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

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(timesheetResponse.Content);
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

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(timesheetResponse.Content);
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
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        public async Task<ServiceEntityResponse<TimesheetStatisticsDto>> GetApprovalStatisticsAsync(string query)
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
                    .PostAsync($"/timesheets/approval-statistics?approverId={ approver.Data.Id }&query={ query }",
                        SerializeRequestPayload(new ApprovalPathSummaryListDto()
                        {
                            ApprovalPathSummaries = approvalPathSummaryResponse.Data
                        }));

                return await MapApiEntityResponseAsync<TimesheetStatisticsDto>(response.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetStatisticsDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimesheetReportResponseDto>> GetTimesheetReportsAsync(DbRequest<TimesheetsCriteria> criteria)
        {
            try
            {
                var apiResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync(
                    $"/{ApiRoute}/searchReports",
                    SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveAllError,
                        $"{ ApiRoute }/searchReports"));
                }

                return await MapApiCollectionResponseAsync<TimesheetReportResponseDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetReportResponseDto>(exception.Message);
            }
        }

        public async Task<ServiceEntityResponse<TimesheetDetailsDto>> GetUserTimesheetAsync(Guid id, Guid userId)
        {
            try
            {
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .GetAsync($"/{ ApiRoute }/{ id }/users/{ userId }");
                if (!apiResponse.IsSuccessStatusCode)

                {
                    throw new Exception(Resource.GetString(
                        CoreResource.RetrieveByIdError,
                        "timesheets", id));
                }

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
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

            var builder = new ExpressionQueryBuilder()
                .AddOperator(ExpressionConstants.OrOperator);
            foreach (var taskId in tasksIds)
            {
                builder.SetProperty(nameof(Task.Id), taskId);
            }

            var taskResponse = await _projectService.GetAllTasksAsync(new DbRequest<TasksCriteria>(
                builder.BuildExpressionQuery()));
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
    }
}
