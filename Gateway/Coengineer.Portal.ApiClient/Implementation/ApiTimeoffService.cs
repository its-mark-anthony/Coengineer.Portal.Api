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
    public class ApiTimeoffService : ApiClientFactoryBase<
        TimeoffDto,
        TimeoffDetailsDto,
        TimeoffCreateDto,
        TimeoffUpdateDto,
        TimeoffsCriteria>, IApiTimeoffService
    {
        private readonly IMapper _mapper;
        private readonly ILogger<ApiTimeoffService> _logger;
        private readonly IApiUserService _apiUserService;
        private readonly IApiModuleService _apiModuleService;
        private readonly IApiApproverService _apiApproverService;
        private readonly IApiApprovalPathService _apiApprovalPathService;
        private readonly IApiApprovalHistoryService _apiApprovalHistoryService;

        public ApiTimeoffService(
            IMapper mapper,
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
            _mapper = mapper;
            _logger = logger;
            _apiUserService = apiUserService;
            _apiModuleService = apiModuleService;
            _apiApproverService = apiApproverService;
            _apiApprovalPathService = apiApprovalPathService;
            _apiApprovalHistoryService = apiApprovalHistoryService;
        }

        public override async Task<Response<TimeoffDetailsDto>> GetEntityAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var response = await ApiHttpClient(requester).GetAsync($"/{ApiRoute}/{id}");
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

                var timeoffResponse = await MapApiEntityResponseAsync<TimeoffDetailsDto>(response.Content);
                if (timeoffResponse.Data == null)
                    return timeoffResponse;

                var statusCriteria = new EntityStatusCriteria()
                {
                    ModuleCode = ModuleCode.Timeoff,
                    EntityIds = new[] { timeoffResponse.Data.Id }
                };
                var timeoffApprovalInfo = await _apiApprovalHistoryService.SearchEntityApprovalInformation(statusCriteria);
                if (!timeoffApprovalInfo.Succeeded)
                {
                    throw new Exception(string.Join(", ", timeoffApprovalInfo.Errors.Select(error => error.Message)));
                }

                var entitiesStatus = timeoffApprovalInfo.Data.FirstOrDefault();
                timeoffResponse.Data.Status = entitiesStatus?.Status ?? ApprovalStatus.WaitingForApproval;
                timeoffResponse.Data.PendingApproverUserId = entitiesStatus?.PendingApproverUserId;
                timeoffResponse.Data.PendingApproverName = entitiesStatus?.PendingApproverName;
                timeoffResponse.Data.IsForFinalApprove = entitiesStatus?.IsForFinalApprove ?? false;

                return timeoffResponse;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public override async Task<Response<List<TimeoffDto>>> SearchEntitiesAsync(
            TimeoffsCriteria criteria,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var entityIds = new List<Guid>();
                if (!criteria.Statuses.IsNullOrEmpty())
                {
                    var historyCriteria = new ApprovalHistoriesCriteria()
                    {
                        ModuleCode = ModuleCode.Timeoff,
                        EntityStatuses = criteria.Statuses,
                        EntityIds = criteria.Id.HasValue
                            ? new[] { criteria.Id.Value } : criteria.Ids,
                        UserIds = criteria.UserId.HasValue
                            ? new[] { criteria.UserId.Value } : criteria.UserIds,
                        ApproverIds = criteria.ApproverId.HasValue
                            ? new[] { criteria.ApproverId.Value } : null,
                        LatestHistoryOnly = true
                    };
                    var historyResponse = await _apiApprovalHistoryService.SearchEntitiesAsync(historyCriteria);
                    if (!historyResponse.Succeeded)
                    {
                        throw new Exception(string.Join(", ", historyResponse.Errors.Select(error => error.Message)));
                    }
                    entityIds.AddRange(historyResponse.Data.Select(history => history.EntityId).Distinct());
                }

                criteria.Ids = entityIds.IsNullOrEmpty() ? null : entityIds;
                var timeoffsRetrieveResponse = await ApiHttpClient(requester)
                    .PostAsync($"/{ApiRoute}/search", SerializeRequestPayload(criteria));
                if (!timeoffsRetrieveResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, $"/{ApiRoute}/search"));
                }

                var timeoffsResponse = await MapApiCollectionResponseAsync<TimeoffDto>(timeoffsRetrieveResponse.Content);
                var statusCriteria = new EntityStatusCriteria()
                {
                    ModuleCode = ModuleCode.Timeoff,
                    EntityIds = timeoffsResponse.Data.Select(timeoff => timeoff.Id).Distinct()
                };
                if (statusCriteria.EntityIds.IsNullOrEmpty())
                    return Response<List<TimeoffDto>>.Success(new List<TimeoffDto>());

                var timeoffApprovalInfo = await _apiApprovalHistoryService.SearchEntityApprovalInformation(statusCriteria);
                if (!timeoffApprovalInfo.Succeeded)
                {
                    throw new Exception(string.Join(", ", timeoffApprovalInfo.Errors.Select(error => error.Message)));
                }

                foreach (var timeoff in timeoffsResponse.Data)
                {
                    var historyDetails = timeoffApprovalInfo.Data.FirstOrDefault(detail => detail.EntityId == timeoff.Id);
                    timeoff.Status = historyDetails?.Status ?? ApprovalStatus.WaitingForApproval;
                    timeoff.IsForFinalApprove = historyDetails?.IsForFinalApprove ?? false;
                }

                return timeoffsResponse;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDto>(exception.Message);
            }
        }

        public async Task<Response<List<TimeoffDetailsDto>>> CreateTimeOffRangeAsync(TimeoffCreateDto payload)
        {
            try
            {
                var userId = UserContext.GetInstance().UserId;
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.Succeeded)
                {
                    throw new Exception(
                        Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));
                }

                var module = moduleResponse.Data;
                var pathApproval = await _apiUserService.GetUserModuleApprovalPathAsync(
                    userId,
                    module.Id);
                if (!pathApproval.Succeeded)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError,
                        $"approvers/user={ userId }&moduleId={ module.Id }"));
                }

                var historyCriteria = new ApprovalHistoriesCriteria()
                {
                    ModuleCode = ModuleCode.Timeoff,
                    UserIds = new[] { userId },
                    EntityStatuses = new[] { ApprovalStatus.Drafted, ApprovalStatus.WaitingForApproval, ApprovalStatus.Approved },
                    LatestHistoryOnly = true
                };
                var getHistoryResponse = await _apiApprovalHistoryService.SearchEntitiesAsync(historyCriteria);
                if (!getHistoryResponse.Succeeded)
                    throw new Exception(string.Join(", ", getHistoryResponse.Errors.Select(err => err.Message)));

                var createPayload = _mapper.Map<TimeoffCreateDetailsDto>(payload);
                createPayload.Ids = getHistoryResponse.Data.Select(history => history.EntityId).Distinct();

                var apiEndpoint = $"/{ApiRoute}";
                var apiResponse = await ApiHttpClient().PostAsync(apiEndpoint, SerializeRequestPayload(createPayload));
                if (!apiResponse.IsSuccessStatusCode)
                {
                    throw new Exception(
                        Resource.GetString(CoreResource.CreateEntityError, apiEndpoint));
                }

                var firstApprover = pathApproval.Data.ApprovalPathItems.FirstOrDefault().Approver;
                var timeoffsResponse = await MapApiCollectionResponseAsync<TimeoffDetailsDto>(apiResponse.Content);
                foreach (var timeoff in timeoffsResponse.Data)
                {
                    timeoff.Status = ApprovalStatus.WaitingForApproval;
                    timeoff.PendingApproverUserId = firstApprover.UserId;
                    timeoff.PendingApproverName = firstApprover.User.FullName;
                }

                return timeoffsResponse;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public override async Task<Response<TimeoffDetailsDto>> UpdateEntityAsync(
            Guid id,
            TimeoffUpdateDto payload,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var timeoffResponse = await GetEntityAsync(id);
                if (!timeoffResponse.Succeeded || timeoffResponse.Data == null)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));
                }

                var timeoff = timeoffResponse.Data;
                if (timeoff.Status != ApprovalStatus.WaitingForApproval
                    && timeoff.Status != ApprovalStatus.Rejected)
                {
                    return MapApiUnprocessableEntityResponse<TimeoffDetailsDto>(
                        Resource.GetString(TimeoffResource.TimeoffApprovalError, timeoff.Status));
                }

                var updateResponse = await ApiHttpClient(ApiRequester.Admin).PutAsync(
                    $"/{ApiRoute}/{id}", SerializeRequestPayload(payload));
                if (!updateResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(TimeoffResource.TimeoffUpdateError, id));

                return await MapApiEntityResponseAsync<TimeoffDetailsDto>(updateResponse.Content);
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
        public async Task<Response<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id, JobReferenceDto jobReference)
        {
            try
            {
                var timeoffResponse = await GetEntityAsync(id);
                if (!timeoffResponse.Succeeded || timeoffResponse.Data == null)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));
                }

                var timeoff = timeoffResponse.Data;
                var currentUserId = UserContext.GetInstance().UserId;
                var approverResponse = await _apiApproverService.GetApproverByUserAsync(currentUserId);
                if (!approverResponse.Succeeded)
                {
                    throw new Exception(string.Join(", ", approverResponse.Errors.Select(error => error.Message)));
                }

                if (timeoff.Status != ApprovalStatus.WaitingForApproval)
                {
                    return MapApiUnprocessableEntityResponse<TimeoffDetailsDto>(
                        Resource.GetString(TimeoffResource.TimeoffApprovalError, timeoff.Status));
                }

                var cancelResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync($"/{ApiRoute}/{id}/cancel",
                    SerializeRequestPayload(jobReference));
                if (!cancelResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(TimeoffResource.TimeoffCancelError, id));

                return await MapApiEntityResponseAsync<TimeoffDetailsDto>(cancelResponse.Content);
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
        public async Task<Response<ApprovalPathDetailsDto>> GetTimeoffApprovalPathAsync()
        {
            try
            {
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.Succeeded)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));

                var user = UserContext.GetInstance();
                var requester = user.HasPermission(PermissionCode.TimeOffManage) ? ApiRequester.Admin : ApiRequester.Secured;
                var approversResponse = await _apiUserService.GetUserModuleApprovalPathAsync(
                    user.UserId,
                    moduleResponse.Data.Id,
                    requester);
                if (!approversResponse.Succeeded)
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
        /// Gets time off approval queue based on request payload
        /// </summary>
        /// <param name="request">Request payload to be obtained</param>
        public async Task<Response<List<TimeoffApprovalQueueDto>>> SearchTimeoffApprovalQueueAsync(
            TimeoffsCriteria criteria,
            bool summaryOnly = false)
        {
            try
            {
                var approvalPathSummaries = await GetApprovalPathSummariesAsync();
                if (approvalPathSummaries.ApprovalPathSummaries.IsNullOrEmpty())
                    return Response<List<TimeoffApprovalQueueDto>>.Success(new List<TimeoffApprovalQueueDto>());

                var userIdsUnderApprover = approvalPathSummaries.ApprovalPathSummaries
                    .SelectMany(pathSummary => pathSummary.UserIds)
                    .ToList();
                if (criteria.UserId.HasValue)
                    userIdsUnderApprover.Add(criteria.UserId.Value);
                if (!criteria.UserIds.IsNullOrEmpty())
                    userIdsUnderApprover.AddRange(criteria.UserIds);

                var historyCriteria = new ApprovalHistoriesCriteria()
                {
                    ModuleCode = ModuleCode.Timeoff,
                    EntityStatuses = criteria.Statuses.IsNullOrEmpty()
                        ? new[] { ApprovalStatus.WaitingForApproval } : criteria.Statuses,
                    EntityIds = criteria.Id.HasValue
                            ? new[] { criteria.Id.Value } : criteria.Ids,
                    UserIds = userIdsUnderApprover.Distinct(),
                    ApproverIds = criteria.ApproverId.HasValue
                            ? new[] { criteria.ApproverId.Value } : null,
                    LatestHistoryOnly = true
                };
                var historyResponse = await _apiApprovalHistoryService.SearchEntitiesAsync(historyCriteria);
                if (!historyResponse.Succeeded)
                {
                    throw new Exception(string.Join(", ", historyResponse.Errors.Select(error => error.Message)));
                }
                var entityLastHistories = historyResponse.Data;

                var entityIds = entityLastHistories
                    .Select(history => history.EntityId)
                    .Distinct();

                var statusCriteria = new EntityStatusCriteria()
                {
                    ModuleCode = ModuleCode.Timeoff,
                    EntityIds = entityIds
                };
                var timeoffApprovalInfo = await _apiApprovalHistoryService.SearchEntityApprovalInformation(statusCriteria);
                if (!timeoffApprovalInfo.Succeeded)
                {
                    throw new Exception(string.Join(", ", timeoffApprovalInfo.Errors.Select(error => error.Message)));
                }
                if (timeoffApprovalInfo.Data.IsNullOrEmpty())
                {
                    return MapApiUnprocessableCollectionResponse<TimeoffApprovalQueueDto>(
                        Resource.GetString("Entity with id {0} doesn't have any status.",
                            string.Join(",", statusCriteria.EntityIds)));
                }

                var timeoffsInfo = timeoffApprovalInfo.Data;
                var approverResponse = await _apiApproverService
                    .GetApproverByUserAsync(UserContext.GetInstance().UserId);
                if (!approverResponse.Succeeded)
                    throw new Exception(string.Join(", ", approverResponse.Errors.Select(err => err.Message)));

                var approver = approverResponse.Data;
                if (summaryOnly)
                {
                    entityIds = entityIds.Where(entityId =>
                            timeoffsInfo.Any(info => info.EntityId == entityId && info.PendingApproverUserId == approver.UserId));
                }
                if (entityIds.IsNullOrEmpty())
                    return Response<List<TimeoffApprovalQueueDto>>.Success(new List<TimeoffApprovalQueueDto>());

                criteria.Ids = entityIds;
                var timeoffsQueueResponse = await ApiHttpClient(ApiRequester.Admin) 
                    .PostAsync($"/{ApiRoute}/approval-queue", SerializeRequestPayload(criteria));
                if (!timeoffsQueueResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError,
                        $"/{ApiRoute}/approval-queue"));
                }

                var timeoffsQueue = await MapApiCollectionResponseAsync<TimeoffApprovalQueueDto>(timeoffsQueueResponse.Content);
                foreach (var timeoff in timeoffsQueue.Data)
                {
                    var historyDetails = timeoffApprovalInfo.Data.FirstOrDefault(detail => detail.EntityId == timeoff.Id);
                    timeoff.Status = historyDetails?.Status ?? ApprovalStatus.WaitingForApproval;
                    timeoff.ProcessedByUserId = historyDetails?.LastApproverUserId;
                    timeoff.ProcessedBy = historyDetails?.LastApproverName;
                    timeoff.NextApproverUserId = historyDetails?.PendingApproverUserId;
                    timeoff.NextApprover = historyDetails?.PendingApproverName;
                    timeoff.PendingApprover = historyDetails != null && historyDetails.PendingApproverUserId.HasValue
                        && historyDetails.PendingApproverUserId.Value == approver.UserId
                            ? PendingApproverType.Mine : PendingApproverType.Unknown; ;
                }

                return timeoffsQueue;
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
        public async Task<Response<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffStatusUpdateDto approveInfo)
        {
            try
            {
                var timeoffResponse = await GetEntityAsync(id, ApiRequester.Admin);
                if (!timeoffResponse.Succeeded || timeoffResponse.Data == null)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));
                }

                var timeoff = timeoffResponse.Data;
                if (timeoff.Status != ApprovalStatus.WaitingForApproval)
                {
                    return MapApiUnprocessableEntityResponse<TimeoffDetailsDto>(
                        Resource.GetString(TimeoffResource.TimeoffApprovalError, timeoff.Status));
                }

                var currentUserId = UserContext.GetInstance().UserId;
                var approverResponse = await _apiApproverService.GetApproverByUserAsync(currentUserId);
                if (!approverResponse.Succeeded)
                {
                    throw new Exception(string.Join(", ", approverResponse.Errors.Select(error => error.Message)));
                }

                var payload = new TimeoffApproveDto()
                {
                    UserId = timeoff.UserId,
                    ApprovalStatus = timeoff.IsForFinalApprove
                        ? ApprovalStatus.Approved : ApprovalStatus.WaitingForApproval,
                    ApproverId = approverResponse.Data.Id,
                    StatusUpdate = approveInfo
                };
                var approveResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/{ApiRoute}/{id}/approve", SerializeRequestPayload(payload));
                if (!approveResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(TimeoffResource.TimeoffApprovalError, id));

                return await MapApiEntityResponseAsync<TimeoffDetailsDto>(approveResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<List<TimeoffDetailsDto>>> ApproveBulkTimeoffAsync(TimeoffBulkStatusUpdateDto bulkApproveInfo)
        {
            try
            {
                var currentUserId = UserContext.GetInstance().UserId;
                var approverResponse = await _apiApproverService.GetApproverByUserAsync(currentUserId);
                if (!approverResponse.Succeeded)
                {
                    throw new Exception(string.Join(", ", approverResponse.Errors.Select(error => error.Message)));
                }

                var request = new TimeoffsCriteria() {
                    Ids = bulkApproveInfo.Ids,
                    Statuses = new[] { ApprovalStatus.WaitingForApproval }
                };
                var timeoffs = await SearchEntitiesAsync(request, ApiRequester.Admin);
                if (timeoffs.Data.Count != bulkApproveInfo.Ids.Count())
                {
                    return MapApiUnprocessableEntityResponse<List<TimeoffDetailsDto>>(
                        Resource.GetString(TimeoffResource.TimeoffsApproveUnprocessableStatus));
                }

                var approvalDetails = new List<BulkStatusChangeDto>();
                var bulkApprovalDetails = _mapper.Map<TimeoffBulkApproveDto>(bulkApproveInfo);
                bulkApprovalDetails.ApproverId = approverResponse.Data.Id;
                foreach (var timeoff in timeoffs.Data)
                {
                    approvalDetails.Add(new BulkStatusChangeDto()
                    {
                        Id = timeoff.Id,
                        UserId = timeoff.UserId,
                        ApprovalStatus = timeoff.IsForFinalApprove
                            ? ApprovalStatus.Approved : ApprovalStatus.WaitingForApproval
                    });
                }
                bulkApprovalDetails.TimeoffApproves = approvalDetails;

                var approveResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/{ApiRoute}/bulk-approve", SerializeRequestPayload(bulkApprovalDetails));
                if (!approveResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(TimeoffResource.TimeoffsApprovalError));

                return await MapApiCollectionResponseAsync<TimeoffDetailsDto>(approveResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<TimeoffDetailsDto>>(exception.Message);
            }
        }

        /// <summary>
        /// Rejects the timeoff based on information provided
        /// </summary>
        /// <param name="id">Id of the time off to be rejected</param>
        /// <param name="rejectInfo">Reject payload of the timeoff</param>
        public async Task<Response<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffStatusUpdateDto rejectInfo)
        {
            try
            {
                var timeoffResponse = await GetEntityAsync(id, ApiRequester.Admin);
                if (!timeoffResponse.Succeeded || timeoffResponse.Data == null)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));
                }

                var timeoff = timeoffResponse.Data;
                if (timeoff.Status != ApprovalStatus.WaitingForApproval)
                {
                    return MapApiUnprocessableEntityResponse<TimeoffDetailsDto>(
                        Resource.GetString(TimeoffResource.TimeoffApprovalError, timeoff.Status));
                }

                var currentUserId = UserContext.GetInstance().UserId;
                var approverResponse = await _apiApproverService.GetApproverByUserAsync(currentUserId);
                if (!approverResponse.Succeeded)
                {
                    throw new Exception(string.Join(", ", approverResponse.Errors.Select(error => error.Message)));
                }

                var payload = new TimeoffRejectDto()
                {
                    UserId = timeoff.UserId,
                    ApproverId = approverResponse.Data.Id,
                    StatusUpdate = rejectInfo
                };
                var rejectionResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/{ApiRoute}/{id}/reject", SerializeRequestPayload(payload));
                if (!rejectionResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(TimeoffResource.TimeoffApprovalError, id));

                return await MapApiEntityResponseAsync<TimeoffDetailsDto>(rejectionResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public async Task<Response<List<TimeoffDetailsDto>>> RejectBulkTimeoffAsync(TimeoffBulkStatusUpdateDto bulkRejectInfo)
        {
            try
            {
                var currentUserId = UserContext.GetInstance().UserId;
                var approverResponse = await _apiApproverService.GetApproverByUserAsync(currentUserId);
                if (!approverResponse.Succeeded)
                {
                    throw new Exception(string.Join(", ", approverResponse.Errors.Select(error => error.Message)));
                }

                var request = new TimeoffsCriteria()
                {
                    Ids = bulkRejectInfo.Ids,
                    Statuses = new[] { ApprovalStatus.WaitingForApproval }
                };
                var timeoffs = await SearchEntitiesAsync(request, ApiRequester.Admin);
                if (timeoffs.Data.Count != bulkRejectInfo.Ids.Count())
                {
                    return MapApiUnprocessableEntityResponse<List<TimeoffDetailsDto>>(
                        Resource.GetString(TimeoffResource.TimeoffsRejectUnprocessableStatus));
                }

                var rejectDetails = new List<BulkStatusChangeDto>();
                var bulkRejectionDetails = _mapper.Map<TimeoffBulkRejectDto>(bulkRejectInfo);
                bulkRejectionDetails.ApproverId = approverResponse.Data.Id;
                foreach (var timeoff in timeoffs.Data)
                {
                    rejectDetails.Add(new BulkStatusChangeDto()
                    {
                        Id = timeoff.Id,
                        UserId = timeoff.UserId
                    });
                }
                bulkRejectionDetails.TimeoffRejects = rejectDetails;

                var rejectResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/{ApiRoute}/bulk-reject", SerializeRequestPayload(bulkRejectionDetails));
                if (!rejectResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(TimeoffResource.TimeoffRejectError));

                return await MapApiCollectionResponseAsync<TimeoffDetailsDto>(rejectResponse.Content);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<List<TimeoffDetailsDto>>(exception.Message);
            }
        }

        /// <summary>
        /// Gets the approver's timeoff statistics based on the provided query
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        public async Task<Response<TimeoffStatisticsDto>> GetApprovalStatisticsAsync()
        {
            try
            {
                var userId = UserContext.GetInstance().UserId;
                var approver = await _apiApproverService.GetApproverByUserAsync(userId);
                if (!approver.Succeeded)
                {
                    throw new Exception(Resource.GetString(CoreResource.DatabaseIssue));
                }
                else if (approver.Data == null)
                {
                    _logger.LogError($"GetApprovalStatisticsAsync - User is not an approver ({userId})");    // TODO: Replace this
                    return Response<TimeoffStatisticsDto>.Success(new TimeoffStatisticsDto());
                }

                var statistics = new TimeoffStatisticsDto();
                var historyStatisticsResponse = await _apiApprovalHistoryService
                    .SearchApprovalStatisticsAsync(approver.Data.Id, ModuleCode.Timeoff);
                if (!historyStatisticsResponse.Succeeded)
                    throw new Exception(string.Join(", ", historyStatisticsResponse.Errors.Select(err => err.Message)));

                statistics.Approvals = historyStatisticsResponse.Data.Approvals;
                statistics.Rejections = historyStatisticsResponse.Data.Rejections;

                var forApprovalsResponse = await SearchTimeoffApprovalQueueAsync(new TimeoffsCriteria());
                if (!forApprovalsResponse.Succeeded)
                    throw new Exception(string.Join(", ", forApprovalsResponse.Errors.Select(err => err.Message)));

                statistics.Pendings = forApprovalsResponse.Data
                    .Count(queue => queue.PendingApprover == PendingApproverType.Mine);
                statistics.PendingOthers = forApprovalsResponse.Data
                    .Count(queue => queue.PendingApprover != PendingApproverType.Mine);

                return Response<TimeoffStatisticsDto>.Success(statistics);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffStatisticsDto>(exception.Message);
            }
        }

        public async Task<Response<List<TimeoffReportResponseDto>>> SearchTimeoffReportsAsync(
            TimeoffsCriteria criteria)
        {
            try
            {
                var historyCriteria = new ApprovalHistoriesCriteria()
                {
                    ModuleCode = ModuleCode.Timeoff,
                    EntityStatuses = new[] { ApprovalStatus.WaitingForApproval, ApprovalStatus.Approved },
                    LatestHistoryOnly = true
                };
                var getHistoryResponse = await _apiApprovalHistoryService.SearchEntitiesAsync(historyCriteria);
                if (!getHistoryResponse.Succeeded)
                    throw new Exception(string.Join(", ", getHistoryResponse.Errors.Select(err => err.Message)));

                criteria.Ids = getHistoryResponse.Data.Select(history => history.EntityId).Distinct();
                var apiResponse = await ApiHttpClient(ApiRequester.Admin)
                    .PostAsync($"/{ApiRoute}/search-reports", SerializeRequestPayload(criteria));

                if (!apiResponse.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError, $"{ ApiRoute }/search-reports"));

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
            if (!moduleResponse.Succeeded)
            {
                throw new Exception(Resource.GetString(
                    CoreResource.RetrieveByIdError,
                    "modules",
                    ModuleCode.Timeoff));
            }

            var approvalPathSummaryResponse = await _apiApprovalPathService.GetPathSummaryByModuleAsync(
                moduleResponse.Data.Id);
            if (!approvalPathSummaryResponse.Succeeded)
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
    }
}
