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
    public class ApiTimesheetService : ApiClientBase, IApiTimesheetService
    {
        private readonly IMapper _mapper;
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
            IMapper mapper,
            IApiProjectService projectService,
            IApiModuleService apiModuleService,
            IApiApproverService apiApproverService,
            IApiApprovalPathService apiApprovalPathService,
            IApiApprovalHistoryService apiApprovalHistoryService,
            IApiUserService apiUserService) :
          base(httpClient, httpClientOptions, apiConfig.TimesheetUrl, ApiConstants.ApiRouteTimesheets)
        {
            _logger = logger;
            _mapper = mapper;
            _projectService = projectService;
            _apiModuleService = apiModuleService;
            _apiApproverService = apiApproverService;
            _apiApprovalPathService = apiApprovalPathService;
            _apiApprovalHistoryService = apiApprovalHistoryService;
            _apiUserService = apiUserService;
        }

        public async Task<Response<TimesheetDetailsDto>> GetTimesheetAsync(Guid id)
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
                if (timesheetResponse.Data == null)
                    return timesheetResponse;

                var statusCriteria = new EntityStatusCriteria()
                {
                    ModuleCode = ModuleCode.Timesheet,
                    EntityIds = new[] { id }
                };
                var timeoffApprovalInfo = await _apiApprovalHistoryService.SearchEntityApprovalInformation(statusCriteria);
                if (!timeoffApprovalInfo.Succeeded)
                {
                    throw new Exception(string.Join(", ", timeoffApprovalInfo.Errors.Select(error => error.Message)));
                }

                var entitiesStatus = timeoffApprovalInfo.Data.FirstOrDefault();

                timesheetResponse.Data.Status = entitiesStatus?.Status ?? ApprovalStatus.Drafted;
                timesheetResponse.Data.PendingApproverUserId = entitiesStatus?.PendingApproverUserId;
                timesheetResponse.Data.PendingApproverName = entitiesStatus?.PendingApproverName;
                timesheetResponse.Data.IsForFinalApprove = entitiesStatus?.IsForFinalApprove ?? false;

                return await MapTaskToTimesheetDailiesAsync(timesheetResponse);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<TimesheetDetailsDto>> GetTimesheetByDateAsync(string date)
        {
            try
            {
                var apiResponse = await ApiHttpClient().GetAsync($"/timesheets/week-range/{date}");
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByRangeError, date));

                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);
                if (timesheetResponse.Data == null)
                    return timesheetResponse;

                var statusCriteria = new EntityStatusCriteria()
                {
                    ModuleCode = ModuleCode.Timesheet,
                    EntityIds = new[] { timesheetResponse.Data.Id }
                };
                var timeoffApprovalInfo = await _apiApprovalHistoryService.SearchEntityApprovalInformation(statusCriteria);
                if (!timeoffApprovalInfo.Succeeded)
                {
                    throw new Exception(string.Join(", ", timeoffApprovalInfo.Errors.Select(error => error.Message)));
                }

                var entitiesStatus = timeoffApprovalInfo.Data.FirstOrDefault();
                timesheetResponse.Data.Status = entitiesStatus?.Status ?? ApprovalStatus.Drafted;
                timesheetResponse.Data.PendingApproverUserId = entitiesStatus?.PendingApproverUserId;
                timesheetResponse.Data.PendingApproverName = entitiesStatus?.PendingApproverName;
                timesheetResponse.Data.IsForFinalApprove = entitiesStatus?.IsForFinalApprove ?? false;

                return await MapTaskToTimesheetDailiesAsync(timesheetResponse);
            }
            catch(Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<List<TimesheetDto>>> SearchTimesheetsAsync(
            TimesheetsCriteriaDto criteria,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                // Gets the corresponding entity ids from approval histories
                var approvalHistories = new List<ApprovalHistoryDto>();
                if (!criteria.Statuses.IsNullOrEmpty())
                {
                    var historyCriteria = new ApprovalHistoriesCriteria()
                    {
                        ModuleCode = ModuleCode.Timesheet,
                        EntityStatuses = criteria.Statuses,
                        LatestHistoryOnly = true
                    };

                    var historyResponse = await _apiApprovalHistoryService.SearchEntitiesAsync(historyCriteria);
                    if (!historyResponse.Succeeded)
                    {
                        throw new Exception(string.Join(", ", historyResponse.Errors.Select(error => error.Message)));
                    }
                    approvalHistories.AddRange(historyResponse.Data);
                }

                // Get all the timesheets based from the obtained approval histories
                criteria.Ids = approvalHistories.Select(entity => entity.EntityId);

                var serviceCriteria = _mapper.Map<TimesheetsCriteria>(criteria);
                var apiResponse = await ApiHttpClient(requester).PostAsync($"/{ApiRoute}/search", SerializeRequestPayload(serviceCriteria));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, "timesheets"));
                }
                var timesheetResponse = await MapApiCollectionResponseAsync<TimesheetDto>(apiResponse.Content);

                // Assign the corresponding status of each records
                timesheetResponse.Data.ForEach(record =>
                {
                    var foundHistory = approvalHistories.Find(history => history.EntityId == record.Id);
                    if (foundHistory == null) { return; }
                    record.Status = foundHistory.EntityStatus;
                });

                return timesheetResponse;

                //var statusCriteria = new EntityStatusCriteria()
                //{
                //    ModuleCode = ModuleCode.Timesheet,
                //    EntityIds = timesheetsResponse.Data.Select(timesheet => timesheet.Id).Distinct()
                //};
                //if (statusCriteria.EntityIds.IsNullOrEmpty())
                //    return Response<List<TimesheetDto>>.Success(new List<TimesheetDto>());

                //var timesheetApprovalInfo = await _apiApprovalHistoryService.SearchEntityApprovalInformation(statusCriteria);
                //if (!timesheetApprovalInfo.Succeeded)
                //{
                //    throw new Exception(string.Join(", ", timesheetApprovalInfo.Errors.Select(error => error.Message)));
                //}

                //foreach (var timesheet in timesheetsResponse.Data)
                //{
                //    var historyDetails = timesheetApprovalInfo.Data.FirstOrDefault(detail => detail.EntityId == timesheet.Id);
                //    timesheet.Status = historyDetails?.Status ?? ApprovalStatus.Drafted;
                //    timesheet.IsForFinalApprove = historyDetails?.IsForFinalApprove ?? false;
                //}
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetDto>(exception.Message);
            }
        }

        public async Task<Response<TimesheetDetailsDto>> SaveTimesheetAsync(TimesheetSaveDto payload)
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

        public async Task<Response<TimesheetDetailsDto>> SubmitTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto payload)
        {
            try
            {
                var timesheetResponse = await GetTimesheetAsync(id);
                if (!timesheetResponse.Succeeded || timesheetResponse.Data == null)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timesheets", id));
                }

                var timesheet = timesheetResponse.Data;
                if (timesheet.Status != ApprovalStatus.Drafted &&
                    timesheet.Status != ApprovalStatus.Reopened)
                {
                    return MapApiUnprocessableEntityResponse<TimesheetDetailsDto>(
                        Resource.GetString(CoreResource.SubmitEntityError, timesheet.Status));
                }

                var statusUpdate = new TimesheetStatusDetailsUpdateDto()
                {
                    UserId = timesheet.UserId,
                    StatusUpdate = payload
                };
                var requester = UserContext.GetInstance().HasPermission(PermissionCode.TimesheetManage)
                        ? ApiRequester.Admin : ApiRequester.Secured;
                var apiResponse = await ApiHttpClient(requester).PostAsync(
                    $"/timesheets/{ id }/submit",
                    SerializeRequestPayload(statusUpdate));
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

        public async Task<Response<TimesheetDetailsDto>> ReopenTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto reopenPayload)
        {
            try
            {
                var timesheetResponse = await GetTimesheetAsync(id);
                if (!timesheetResponse.Succeeded || timesheetResponse.Data == null)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timesheets", id));
                }

                var timesheet = timesheetResponse.Data;
                if (timesheet.Status != ApprovalStatus.Approved &&
                    timesheet.Status != ApprovalStatus.WaitingForApproval &&
                    timesheet.Status != ApprovalStatus.Rejected)
                {
                    return MapApiUnprocessableEntityResponse<TimesheetDetailsDto>(
                        Resource.GetString(CoreResource.SubmitEntityError, timesheet.Status));
                }

                var statusUpdate = new TimesheetStatusDetailsUpdateDto()
                {
                    UserId = timesheet.UserId,
                    StatusUpdate = reopenPayload
                };
                var requester = UserContext.GetInstance().HasPermission(PermissionCode.TimesheetManage)
                        ? ApiRequester.Admin : ApiRequester.Secured;
                var apiResponse = await ApiHttpClient(requester).PostAsync(
                    $"/timesheets/{ id }/reopen",
                    SerializeRequestPayload(statusUpdate));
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

        public async Task<Response<ApprovalPathDetailsDto>> GetTimesheetApprovalPathAsync()
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timesheet);
                if (!moduleResponse.Succeeded)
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
                if (!approversResponse.Succeeded)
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

        //public async Task<Response<List<TimesheetApprovalQueueDto>>> SearchTimesheetApprovalQueueAsync(
        //    TimesheetsCriteria criteria,
        //    bool summaryOnly = false)
        //{
        //    try
        //    {
        //        var approvalPathSummaries = await GetApprovalPathSummariesAsync();
        //        if (approvalPathSummaries.ApprovalPathSummaries.IsNullOrEmpty())
        //            return Response<List<TimesheetApprovalQueueDto>>.Success(new List<TimesheetApprovalQueueDto>());

        //        var userIdsUnderApprover = approvalPathSummaries.ApprovalPathSummaries
        //            .SelectMany(pathSummary => pathSummary.UserIds)
        //            .ToList();
        //        if (criteria.UserId.HasValue)
        //            userIdsUnderApprover.Add(criteria.UserId.Value);
        //        if (!criteria.UserIds.IsNullOrEmpty())
        //            userIdsUnderApprover.AddRange(criteria.UserIds);

        //        var historyCriteria = new ApprovalHistoriesCriteria()
        //        {
        //            ModuleCode = ModuleCode.Timesheet,
        //            EntityStatuses = criteria.Statuses.IsNullOrEmpty()
        //                ? new[] { ApprovalStatus.WaitingForApproval } : criteria.Statuses,
        //            EntityIds = criteria.Id.HasValue
        //                    ? new[] { criteria.Id.Value } : criteria.Ids,
        //            UserIds = userIdsUnderApprover.Distinct(),
        //            ApproverIds = criteria.ApproverId.HasValue
        //                    ? new[] { criteria.ApproverId.Value } : null,
        //            LatestHistoryOnly = true
        //        };
        //        var historyResponse = await _apiApprovalHistoryService.SearchEntitiesAsync(historyCriteria);
        //        if (!historyResponse.Succeeded)
        //        {
        //            throw new Exception(string.Join(", ", historyResponse.Errors.Select(error => error.Message)));
        //        }
        //        var entityLastHistories = historyResponse.Data;

        //        var entityIds = entityLastHistories
        //            .Select(history => history.EntityId)
        //            .Distinct();

        //        var statusCriteria = new EntityStatusCriteria()
        //        {
        //            ModuleCode = ModuleCode.Timesheet,
        //            EntityIds = entityIds
        //        };
        //        var timesheetApprovalInfo = await _apiApprovalHistoryService.SearchEntityApprovalInformation(statusCriteria);
        //        if (!timesheetApprovalInfo.Succeeded)
        //        {
        //            throw new Exception(string.Join(", ", timesheetApprovalInfo.Errors.Select(error => error.Message)));
        //        }

        //        var timesheetsInfo = timesheetApprovalInfo.Data;
        //        var approverResponse = await _apiApproverService
        //            .GetApproverByUserAsync(UserContext.GetInstance().UserId);
        //        if (!approverResponse.Succeeded)
        //            throw new Exception(string.Join(", ", approverResponse.Errors.Select(err => err.Message)));

        //        var approver = approverResponse.Data;
        //        if (summaryOnly)
        //        {
        //            entityIds = entityIds.Where(entityId =>
        //                    timesheetsInfo.Any(info => info.EntityId == entityId && info.PendingApproverUserId == approver.UserId));
        //        }
        //        if (entityIds.IsNullOrEmpty())
        //            return Response<List<TimesheetApprovalQueueDto>>.Success(new List<TimesheetApprovalQueueDto>());

        //        criteria.Ids = entityIds;
        //        var offHistoryRequest = new ApprovalHistoriesCriteria()
        //        {
        //            ModuleCode = ModuleCode.Timeoff,
        //            EntityStatuses = new[] { ApprovalStatus.Approved, ApprovalStatus.WaitingForApproval },
        //            UserIds = historyCriteria.UserIds
        //        };

        //        var offHistoryResponse = await _apiApprovalHistoryService.SearchEntitiesAsync(offHistoryRequest);
        //        if (!offHistoryResponse.Succeeded)
        //        {
        //            throw new Exception(string.Join(", ", offHistoryResponse.Errors.Select(error => error.Message)));
        //        }
        //        criteria.TimeoffIds = offHistoryResponse.Data.Select(history => history.EntityId).Distinct();

        //        var timesheetsQueueResponse = await ApiHttpClient(ApiRequester.Admin)
        //            .PostAsync($"/{ApiRoute}/approval-queue", SerializeRequestPayload(criteria));
        //        if (!timesheetsQueueResponse.IsSuccessStatusCode)
        //        {
        //            throw new Exception(Resource.GetString(CoreResource.RetrieveAllError,
        //                $"/{ApiRoute}/approval-queue"));
        //        }

        //        var timesheetsQueue = await MapApiCollectionResponseAsync<TimesheetApprovalQueueDto>(timesheetsQueueResponse.Content);
        //        foreach (var timesheet in timesheetsQueue.Data)
        //        {
        //            var historyDetails = timesheetApprovalInfo.Data.FirstOrDefault(detail => detail.EntityId == timesheet.Id);
        //            timesheet.Status = historyDetails?.Status ?? ApprovalStatus.Drafted;
        //            timesheet.ProcessedByUserId = historyDetails?.LastApproverUserId;
        //            timesheet.ProcessedBy = historyDetails?.LastApproverName;
        //            timesheet.NextApproverUserId = historyDetails?.PendingApproverUserId;
        //            timesheet.NextApprover = historyDetails?.PendingApproverName;
        //            timesheet.PendingApprover = historyDetails != null && historyDetails.PendingApproverUserId.HasValue
        //                && historyDetails.PendingApproverUserId.Value == approver.UserId
        //                    ? PendingApproverType.Mine : PendingApproverType.Unknown;
        //        }

        //        return timesheetsQueue;
        //    }
        //    catch (Exception exception)
        //    {
        //        _logger.LogError(exception.Message);
        //        return MapApiErrorCollectionResponse<TimesheetApprovalQueueDto>(exception.Message);
        //    }
        //}

        public async Task<Response<List<TimesheetOverdueDto>>> SearchTimesheetOverdueAsync(
            TimesheetsCriteria criteria)
        {
            try
            {
                var requester = UserContext.GetInstance().HasPermission(PermissionCode.TimesheetManage)
                    ? ApiRequester.Admin : ApiRequester.Secured;
                var historyCriteria = new ApprovalHistoriesCriteria()
                {
                    EntityStatuses = CommonUtility.GetUnsubmittedStatuses(),
                    LatestHistoryOnly = true,
                    ModuleCode = ModuleCode.Timesheet,
                    UserIds = criteria.UserIds
                };
                var getHistoryResponse = await _apiApprovalHistoryService
                    .SearchEntitiesAsync(historyCriteria, requester);
                if (!getHistoryResponse.Succeeded)
                    throw new Exception(string.Join(", ", getHistoryResponse.Errors.Select(err => err.Message)));

                var offHistoryRequest = new ApprovalHistoriesCriteria()
                {
                    ModuleCode = ModuleCode.Timeoff,
                    EntityStatuses = new[] { ApprovalStatus.Approved, ApprovalStatus.WaitingForApproval },
                    UserIds = historyCriteria.UserIds
                };
                var offHistoryResponse = await _apiApprovalHistoryService
                    .SearchEntitiesAsync(offHistoryRequest, requester);
                if (!offHistoryResponse.Succeeded)
                {
                    throw new Exception(string.Join(", ", offHistoryResponse.Errors.Select(error => error.Message)));
                }

                criteria.TimeoffIds = offHistoryResponse.Data.Select(history => history.EntityId).Distinct();
                criteria.Ids = getHistoryResponse.Data.Select(history => history.EntityId).Distinct();
                var apiResponse = await ApiHttpClient(requester).PostAsync(
                    $"/{ApiRoute}/overdue", SerializeRequestPayload(criteria));
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.SubmitEntityError));

                return await MapApiCollectionResponseAsync<TimesheetOverdueDto>(apiResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimesheetOverdueDto>(exception.Message);
            }
        }

        public async Task<Response<TimesheetDetailsDto>> ApproveTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto approveInfo)
        {
            try
            {
                var timesheetResponse = await GetTimesheetAsync(id);
                if (!timesheetResponse.Succeeded || timesheetResponse.Data == null)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timesheets", id));
                }

                var timesheet = timesheetResponse.Data;
                if (timesheet.Status != ApprovalStatus.WaitingForApproval)
                {
                    return MapApiUnprocessableEntityResponse<TimesheetDetailsDto>(
                        Resource.GetString(CoreResource.SubmitEntityError, timesheet.Status));
                }

                var currentUserId = UserContext.GetInstance().UserId;
                var approverResponse = await _apiApproverService.GetApproverByUserAsync(currentUserId);
                if (!approverResponse.Succeeded)
                {
                    throw new Exception(string.Join(", ", approverResponse.Errors.Select(error => error.Message)));
                }

                var payload = new TimesheetStatusDetailsUpdateDto()
                {
                    ApproverId = approverResponse.Data.Id,
                    StatusUpdate = approveInfo,
                    ApprovalStatus = timesheet.IsForFinalApprove
                        ? ApprovalStatus.Approved : ApprovalStatus.WaitingForApproval,
                    UserId = timesheet.UserId
                };

                var approveResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync($"/timesheets/{ id }/approve",
                    SerializeRequestPayload(payload));
                if (!approveResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.ApproveEntityError, "timesheets", id));

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(approveResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        //public async Task<Response<List<TimesheetDetailsDto>>> ApproveBulkTimesheetAsync(TimesheetBulkStatusUpdateDto approvalBulkInfo)
        //{
        //    try
        //    {
        //        var currentUserId = UserContext.GetInstance().UserId;
        //        var approverResponse = await _apiApproverService.GetApproverByUserAsync(currentUserId);
        //        if (!approverResponse.Succeeded)
        //        {
        //            throw new Exception(string.Join(", ", approverResponse.Errors.Select(error => error.Message)));
        //        }

        //        var request = new TimesheetsCriteria()
        //        {
        //            Ids = approvalBulkInfo.Ids,
        //            Statuses = new[] { ApprovalStatus.WaitingForApproval }
        //        };
        //        var timesheets = await SearchTimesheetsAsync(request, ApiRequester.Admin);
        //        if (timesheets.Data.Count != approvalBulkInfo.Ids.Count())
        //        {
        //            return MapApiUnprocessableEntityResponse<List<TimesheetDetailsDto>>(
        //                Resource.GetString(TimeoffResource.TimesheetsApproveUnprocessableStatus));
        //        }

        //        var approvalDetails = new List<BulkStatusChangeDto>();
        //        var bulkApprovalDetails = _mapper.Map<TimesheetBulkApproveDto>(approvalBulkInfo);
        //        bulkApprovalDetails.ApproverId = approverResponse.Data.Id;
        //        foreach (var timesheet in timesheets.Data)
        //        {
        //            approvalDetails.Add(new BulkStatusChangeDto()
        //            {
        //                Id = timesheet.Id,
        //                UserId = timesheet.UserId,
        //                ApprovalStatus = timesheet.IsForFinalApprove
        //                    ? ApprovalStatus.Approved : ApprovalStatus.WaitingForApproval
        //            });
        //        }
        //        bulkApprovalDetails.TimesheetApproves = approvalDetails;

        //        var approveResponse = await ApiHttpClient(ApiRequester.Admin)
        //            .PostAsync($"/{ApiRoute}/bulk-approve", SerializeRequestPayload(bulkApprovalDetails));
        //        if (!approveResponse.IsSuccessStatusCode)
        //            throw new Exception(Resource.GetString(CoreResource.ApproveEntityError, "timesheets"));

        //        return await MapApiCollectionResponseAsync<TimesheetDetailsDto>(approveResponse.Content);
        //    }
        //    catch(Exception exception)
        //    {
        //        _logger.LogError(exception.Message);
        //        return MapApiErrorEntityResponse<List<TimesheetDetailsDto>>(exception.Message);
        //    }
        //}

        public async Task<Response<TimesheetDetailsDto>> RejectTimesheetAsync(
            Guid id,
            TimesheetStatusUpdateDto rejectInfo)
        {
            try
            {
                var timesheetResponse = await GetTimesheetAsync(id);
                if (!timesheetResponse.Succeeded || timesheetResponse.Data == null)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timesheets", id));
                }

                var timesheet = timesheetResponse.Data;
                if (timesheet.Status != ApprovalStatus.WaitingForApproval)
                {
                    return MapApiUnprocessableEntityResponse<TimesheetDetailsDto>(
                        Resource.GetString(CoreResource.SubmitEntityError, timesheet.Status));
                }

                var currentUserId = UserContext.GetInstance().UserId;
                var approverResponse = await _apiApproverService.GetApproverByUserAsync(currentUserId);
                if (!approverResponse.Succeeded)
                {
                    throw new Exception(string.Join(", ", approverResponse.Errors.Select(error => error.Message)));
                }

                var payload = new TimesheetStatusDetailsUpdateDto()
                {
                    ApproverId = approverResponse.Data.Id,
                    StatusUpdate = rejectInfo,
                    UserId = timesheet.UserId
                };

                var rejectResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync($"/timesheets/{ id }/reject",
                    SerializeRequestPayload(payload));
                if (!rejectResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RejectEntityError, "timesheets", id));

                return await MapApiEntityResponseAsync<TimesheetDetailsDto>(rejectResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        //public async Task<Response<List<TimesheetDetailsDto>>> RejectBulkTimesheetAsync(TimesheetBulkStatusUpdateDto rejectBulkInfo)
        //{
        //    try
        //    {
        //        var currentUserId = UserContext.GetInstance().UserId;
        //        var approverResponse = await _apiApproverService.GetApproverByUserAsync(currentUserId);
        //        if (!approverResponse.Succeeded)
        //        {
        //            throw new Exception(string.Join(", ", approverResponse.Errors.Select(error => error.Message)));
        //        }

        //        var request = new TimesheetsCriteria()
        //        {
        //            Ids = rejectBulkInfo.Ids,
        //            Statuses = new[] { ApprovalStatus.WaitingForApproval }
        //        };
        //        var timesheets = await SearchTimesheetsAsync(request, ApiRequester.Admin);
        //        if (timesheets.Data.Count != rejectBulkInfo.Ids.Count())
        //        {
        //            return MapApiUnprocessableEntityResponse<List<TimesheetDetailsDto>>(
        //                Resource.GetString(TimeoffResource.TimesheetsRejectUnprocessableStatus));
        //        }

        //        var rejectDetails = new List<BulkStatusChangeDto>();
        //        var bulkRejectionDetails = _mapper.Map<TimesheetBulkRejectDto>(rejectBulkInfo);
        //        bulkRejectionDetails.ApproverId = approverResponse.Data.Id;
        //        foreach (var timesheet in timesheets.Data)
        //        {
        //            rejectDetails.Add(new BulkStatusChangeDto()
        //            {
        //                Id = timesheet.Id,
        //                UserId = timesheet.UserId
        //            });
        //        }
        //        bulkRejectionDetails.TimesheetRejects= rejectDetails;

        //        var rejectResponse = await ApiHttpClient(ApiRequester.Admin)
        //            .PostAsync($"/{ApiRoute}/bulk-reject", SerializeRequestPayload(bulkRejectionDetails));
        //        if (!rejectResponse.IsSuccessStatusCode)
        //            throw new Exception(Resource.GetString(TimeoffResource.TimeoffRejectError));

        //        return await MapApiCollectionResponseAsync<TimesheetDetailsDto>(rejectResponse.Content);
        //    }
        //    catch(Exception exception)
        //    {
        //        _logger.LogError(exception.Message);
        //        return MapApiErrorEntityResponse<List<TimesheetDetailsDto>>(exception.Message);
        //    }
        //}

        //public async Task<Response<TimesheetStatisticsDto>> GetApprovalStatisticsAsync()
        //{
        //    try
        //    {
        //        var userId = UserContext.GetInstance().UserId;
        //        var approver = await _apiApproverService.GetApproverByUserAsync(userId);
        //        if (!approver.Succeeded)
        //        {
        //            throw new Exception(Resource.GetString(CoreResource.DatabaseIssue));
        //        }
        //        else if (approver.Data == null)
        //        {
        //            _logger.LogError($"GetApprovalStatisticsAsync - User is not an approver ({userId})");    // TODO: Replace this
        //            return Response<TimesheetStatisticsDto>.Success(new TimesheetStatisticsDto());
        //        }

        //        var statistics = new TimesheetStatisticsDto();
        //        var historyStatisticsResponse = await _apiApprovalHistoryService
        //            .SearchApprovalStatisticsAsync(approver.Data.Id, ModuleCode.Timesheet);
        //        if (!historyStatisticsResponse.Succeeded)
        //            throw new Exception(string.Join(", ", historyStatisticsResponse.Errors.Select(err => err.Message)));

        //        statistics.Approvals = historyStatisticsResponse.Data.Approvals;
        //        statistics.Rejections = historyStatisticsResponse.Data.Rejections;

        //        var forApprovalsResponse = await SearchTimesheetApprovalQueueAsync(new TimesheetsCriteria());
        //        if (!forApprovalsResponse.Succeeded)
        //            throw new Exception(string.Join(", ", forApprovalsResponse.Errors.Select(err => err.Message)));

        //        statistics.Pendings = forApprovalsResponse.Data
        //            .Count(queue => queue.PendingApprover == PendingApproverType.Mine);
        //        statistics.PendingOthers = forApprovalsResponse.Data
        //            .Count(queue => queue.PendingApprover != PendingApproverType.Mine);

        //        return Response<TimesheetStatisticsDto>.Success(statistics);
        //    }
        //    catch (Exception exception)
        //    {
        //        _logger.LogError(exception.Message);
        //        return MapApiErrorEntityResponse<TimesheetStatisticsDto>(exception.Message);
        //    }
        //}

        public async Task<Response<List<TimesheetReportResponseDto>>> GetTimesheetReportsAsync(TimesheetsCriteria criteria)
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

        public async Task<Response<TimesheetDetailsDto>> GetUserTimesheetWeekRangeAsync(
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
                if (timesheetResponse.Data == null)
                    return timesheetResponse;

                var statusCriteria = new EntityStatusCriteria()
                {
                    ModuleCode = ModuleCode.Timesheet,
                    EntityIds = new[] { timesheetResponse.Data.Id }
                };
                var timeoffApprovalInfo = await _apiApprovalHistoryService.SearchEntityApprovalInformation(statusCriteria);
                if (!timeoffApprovalInfo.Succeeded)
                {
                    throw new Exception(string.Join(", ", timeoffApprovalInfo.Errors.Select(error => error.Message)));
                }

                var entitiesStatus = timeoffApprovalInfo.Data.FirstOrDefault();
                timesheetResponse.Data.Status = entitiesStatus?.Status ?? ApprovalStatus.Drafted;
                timesheetResponse.Data.PendingApproverUserId = entitiesStatus?.PendingApproverUserId;
                timesheetResponse.Data.PendingApproverName = entitiesStatus?.PendingApproverName;
                timesheetResponse.Data.IsForFinalApprove = entitiesStatus?.IsForFinalApprove ?? false;

                return await MapTaskToTimesheetDailiesAsync(timesheetResponse);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<TimesheetDetailsDto>> CloneTimesheetAsync(Guid id)
        {
            try
            {
                var apiResponse = await ApiHttpClient().PostAsync($"/{ ApiRoute }/clone/{ id }", null);
                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByRangeError, id)); // TODO: Clone

                var timesheetResponse = await MapApiEntityResponseAsync<TimesheetDetailsDto>(apiResponse.Content);

                return await MapTaskToTimesheetDailiesAsync(timesheetResponse);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimesheetDetailsDto>(exception.Message);
            }
        }

        private async Task<Response<TimesheetDetailsDto>> MapTaskToTimesheetDailiesAsync(
            Response<TimesheetDetailsDto> timesheetResponse)
        {
            var tasksIds = (timesheetResponse.Data != null && timesheetResponse.Data.TimesheetDailies != null) ?
                            timesheetResponse.Data.TimesheetDailies
                                .Select(daily => daily.TimesheetEntries.Select(entry => entry.TaskId))
                                .SelectMany(taskGroup => taskGroup)
                                .Distinct() : new List<Guid>();
            if (tasksIds.IsNullOrEmpty())
                return timesheetResponse;

            var taskCriteria = new TasksCriteria() { Ids = tasksIds };
            var taskResponse = await _projectService.SearchProjectTasksAsync(Guid.Empty, taskCriteria);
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

        private static void ValidateTimesheetEntities(TimesheetSaveDto payload)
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

        //private async Task<ApprovalPathSummaryListDto> GetApprovalPathSummariesAsync()
        //{
        //    var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timesheet);
        //    if (!moduleResponse.Succeeded)
        //    {
        //        throw new Exception(Resource.GetString(
        //            CoreResource.RetrieveByIdError,
        //            "modules",
        //            ModuleCode.Timesheet));
        //    }

        //    var approvalPathSummaryResponse = await _apiApprovalPathService
        //        .GetPathSummaryByModuleAsync(moduleResponse.Data.Id);
        //    if (!approvalPathSummaryResponse.Succeeded)
        //    {
        //        throw new Exception(Resource.GetString(
        //            CoreResource.RetrieveByIdError,
        //            "info/module",
        //            moduleResponse.Data.Id));
        //    }

        //    return new ApprovalPathSummaryListDto()
        //    {
        //        ApprovalPathSummaries = approvalPathSummaryResponse.Data
        //    };
        //}
    }
}
