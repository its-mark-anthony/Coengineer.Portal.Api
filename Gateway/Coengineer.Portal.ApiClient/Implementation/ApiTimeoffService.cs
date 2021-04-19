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
using NodaTime;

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

        public override async Task<ServiceEntityResponse<TimeoffDetailsDto>> GetEntityAsync(
            Guid id,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var statusCriteria = new EntityStatusCriteria()
                {
                    ModuleCode = ModuleCode.Timeoff,
                    EntityIds = new[] { id }
                };
                var timeoffApprovalInfo = await _apiApprovalHistoryService.SearchEntityApprovalInformation(statusCriteria);
                if (!timeoffApprovalInfo.IsSuccessful)
                {
                    throw new Exception(string.Join(", ", timeoffApprovalInfo.Errors.Select(error => error.Message)));
                }
                if (timeoffApprovalInfo.Data.IsNullOrEmpty())
                {
                    return MapApiUnprocessableEntityResponse<TimeoffDetailsDto>(
                        Resource.GetString("Entity with id {0} doesn't have any status.", id));
                }

                var entitiesStatus = timeoffApprovalInfo.Data.FirstOrDefault();
                var response = await ApiHttpClient(requester).GetAsync($"/{ApiRoute}/{id}");
                if (!response.IsSuccessStatusCode)
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, ApiRoute, id));

                var timeoffResponse = await MapApiEntityResponseAsync<TimeoffDetailsDto>(response.Content);

                timeoffResponse.Data.Status = entitiesStatus.Status;
                timeoffResponse.Data.PendingApproverId = entitiesStatus.PendingApproverId;
                timeoffResponse.Data.PendingApproverName = entitiesStatus.PendingApproverName;
                timeoffResponse.Data.IsForFinalApprove = entitiesStatus.IsForFinalApprove;

                return timeoffResponse;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffDetailsDto>(exception.Message);
            }
        }

        public override async Task<ServiceCollectionResponse<TimeoffDto>> SearchEntitiesAsync(
            TimeoffsCriteria criteria,
            Paging paging,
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
                            ? new[] { criteria.Id.Value } : null,
                        UserIds = criteria.UserId.HasValue
                            ? new[] { criteria.UserId.Value } : criteria.UserIds,
                        ApproverIds = criteria.ApproverId.HasValue
                            ? new[] { criteria.ApproverId.Value } : null,
                        LatestHistoryOnly = true
                    };
                    var historyResponse = await _apiApprovalHistoryService.SearchEntitiesAsync(historyCriteria, new Paging());
                    if (!historyResponse.IsSuccessful)
                    {
                        throw new Exception(string.Join(", ", historyResponse.Errors.Select(error => error.Message)));
                    }
                    entityIds.AddRange(historyResponse.Data.Select(history => history.EntityId).Distinct());
                }

                criteria.Ids = entityIds.IsNullOrEmpty() ? null : entityIds;
                var timeoffsRetrieveResponse = await ApiHttpClient(requester)
                    .PostAsync(paging.ToParameterString($"/{ApiRoute}/search"), SerializeRequestPayload(criteria));
                if (!timeoffsRetrieveResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError,
                        paging.ToParameterString($"/{ApiRoute}")));
                }

                var timeoffsResponse = await MapApiCollectionResponseAsync<TimeoffDto>(timeoffsRetrieveResponse.Content);
                var statusCriteria = new EntityStatusCriteria()
                {
                    ModuleCode = ModuleCode.Timeoff,
                    EntityIds = timeoffsResponse.Data.Select(timeoff => timeoff.Id).Distinct()
                };
                var timeoffApprovalInfo = await _apiApprovalHistoryService.SearchEntityApprovalInformation(statusCriteria);
                if (!timeoffApprovalInfo.IsSuccessful)
                {
                    throw new Exception(string.Join(", ", timeoffApprovalInfo.Errors.Select(error => error.Message)));
                }
                if (timeoffApprovalInfo.Data.IsNullOrEmpty())
                {
                    return MapApiUnprocessableCollectionResponse<TimeoffDto>(
                        Resource.GetString("Entity with id {0} doesn't have any status.",
                            string.Join(",", statusCriteria.EntityIds)));
                }

                foreach (var timeoff in timeoffsResponse.Data)
                {
                    var historyDetails = timeoffApprovalInfo.Data.FirstOrDefault(detail => detail.EntityId == timeoff.Id);
                    timeoff.Status = historyDetails.Status;
                }

                return timeoffsResponse;
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return MapApiErrorCollectionResponse<TimeoffDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimeoffDetailsDto>> CreateTimeOffRangeAsync(TimeoffCreateDto payload)
        {
            try
            {
                var userId = UserContext.GetInstance().UserId;
                var moduleResponse = await _apiModuleService.GetModuleByCodeAsync(ModuleCode.Timeoff);
                if (!moduleResponse.IsSuccessful)
                {
                    throw new Exception(
                        Resource.GetString(CoreResource.RetrieveByIdError, "modules", ModuleCode.Timeoff));
                }

                var module = moduleResponse.Data;
                var pathApproval = await _apiUserService.GetUserModuleApprovalPathAsync(
                    userId,
                    module.Id);
                if (!pathApproval.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError,
                        $"approvers/user={ userId }&moduleId={ module.Id }"));
                }

                var historyCriteria = new ApprovalHistoriesCriteria()
                {
                    UserIds = new[] { userId },
                    EntityStatuses = new[] { ApprovalStatus.Drafted, ApprovalStatus.WaitingForApproval, ApprovalStatus.Approved },
                    LatestHistoryOnly = true
                };
                var getHistoryResponse = await _apiApprovalHistoryService
                    .SearchEntitiesAsync(historyCriteria, new Paging());
                if (!getHistoryResponse.IsSuccessful)
                    throw new Exception(string.Join(", ", getHistoryResponse.Errors.Select(err => err.Message)));

                var createPayload = _mapper.Map<TimeoffCreateDetailsDto>(payload);
                createPayload.Ids = getHistoryResponse.Data.Select(history => history.EntityId).Distinct(); ;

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
                    timeoff.PendingApproverId = firstApprover.Id;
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

        public override async Task<ServiceEntityResponse<TimeoffDetailsDto>> UpdateEntityAsync(
            Guid id,
            TimeoffUpdateDto payload,
            ApiRequester requester = ApiRequester.Secured)
        {
            try
            {
                var timeoffResponse = await GetEntityAsync(id);
                if (!timeoffResponse.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));
                }

                var timeoff = timeoffResponse.Data;
                if (timeoff.Status != ApprovalStatus.WaitingForApproval)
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
        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> CancelTimeoffAsync(Guid id)
        {
            try
            {
                var timeoffResponse = await GetEntityAsync(id);
                if (!timeoffResponse.IsSuccessful)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveByIdError, "timeoffs", id));
                }

                var timeoff = timeoffResponse.Data;
                var currentUserId = UserContext.GetInstance().UserId;
                var approverResponse = await _apiApproverService.GetApproverByUserAsync(currentUserId);
                if (!approverResponse.IsSuccessful)
                {
                    throw new Exception(string.Join(", ", approverResponse.Errors.Select(error => error.Message)));
                }

                if (timeoff.Status != ApprovalStatus.WaitingForApproval)
                {
                    return MapApiUnprocessableEntityResponse<TimeoffDetailsDto>(
                        Resource.GetString(TimeoffResource.TimeoffApprovalError, timeoff.Status));
                }

                var cancelResponse = await ApiHttpClient(ApiRequester.Admin).PostAsync($"/{ApiRoute}/{id}/cancel", null);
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
        /// Gets time off approval queue based on request payload
        /// </summary>
        /// <param name="request">Request payload to be obtained</param>
        public async Task<ServiceCollectionResponse<TimeoffApprovalQueueDto>> SearchTimeoffApprovalQueueAsync(
            TimeoffApprovalsCriteria criteria,
            Paging paging)
        {
            try
            {
                var approvalPathSummaries = await GetApprovalPathSummariesAsync();
                if (approvalPathSummaries.ApprovalPathSummaries.IsNullOrEmpty())
                    return new ServiceCollectionResponse<TimeoffApprovalQueueDto>();

                var userIdsUnderApprover = approvalPathSummaries.ApprovalPathSummaries
                    .SelectMany(pathSummary => pathSummary.UserIds)
                    .ToList();
                if (criteria.UserId.HasValue)
                    userIdsUnderApprover.Add(criteria.UserId.Value);
                if (!criteria.UserIds.IsNullOrEmpty())
                    userIdsUnderApprover.AddRange(criteria.UserIds);

                var historyCriteria = new ApprovalHistoriesCriteria()
                {
                    EntityStatuses = criteria.Statuses.IsNullOrEmpty()
                        ? new[] { ApprovalStatus.WaitingForApproval } : criteria.Statuses,
                    EntityIds = criteria.Id.HasValue
                            ? new[] { criteria.Id.Value } : criteria.Ids,
                    UserIds = userIdsUnderApprover.Distinct(),
                    ApproverIds = criteria.ApproverId.HasValue
                            ? new[] { criteria.ApproverId.Value } : null,
                    LatestHistoryOnly = true
                };
                var historyResponse = await _apiApprovalHistoryService.SearchEntitiesAsync(historyCriteria, new Paging());
                if (!historyResponse.IsSuccessful)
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
                if (!timeoffApprovalInfo.IsSuccessful)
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
                if (!approverResponse.IsSuccessful)
                    throw new Exception(string.Join(", ", approverResponse.Errors.Select(err => err.Message)));

                var approver = approverResponse.Data;
                if (criteria.SummaryOnly)
                {
                    entityIds = entityIds.Where(entityId =>
                            timeoffsInfo.Any(info => info.EntityId == entityId && info.PendingApproverId == approver.Id));
                }
                criteria.Ids = entityIds;

                var timeoffsQueueResponse = await ApiHttpClient(ApiRequester.Admin) 
                    .PostAsync(paging.ToParameterString($"/{ApiRoute}/approval-queue"), SerializeRequestPayload(criteria));
                if (!timeoffsQueueResponse.IsSuccessStatusCode)
                {
                    throw new Exception(Resource.GetString(CoreResource.RetrieveAllError,
                        paging.ToParameterString($"/{ApiRoute}")));
                }

                var timeoffsQueue = await MapApiCollectionResponseAsync<TimeoffApprovalQueueDto>(timeoffsQueueResponse.Content);
                foreach (var timeoff in timeoffsQueue.Data)
                {
                    var historyDetails = timeoffApprovalInfo.Data.FirstOrDefault(detail => detail.EntityId == timeoff.Id);
                    timeoff.Status = historyDetails.Status;
                    timeoff.ProcessedById = historyDetails.LastApproverId;
                    timeoff.ProcessedBy = historyDetails.LastApproverName;
                    timeoff.NextApproverId = historyDetails.PendingApproverId;
                    timeoff.NextApprover = historyDetails.PendingApproverName;
                    timeoff.PendingApprover = historyDetails.PendingApproverId.HasValue
                        && historyDetails.PendingApproverId.Value == approver.Id
                            ? PendingApproverType.Mine : PendingApproverType.Unknown;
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
        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> ApproveTimeoffAsync(Guid id, TimeoffStatusUpdate approveInfo)
        {
            try
            {
                var timeoffResponse = await GetEntityAsync(id, ApiRequester.Admin);
                if (!timeoffResponse.IsSuccessful)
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
                if (!approverResponse.IsSuccessful)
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

        /// <summary>
        /// Rejects the timeoff based on information provided
        /// </summary>
        /// <param name="id">Id of the time off to be rejected</param>
        /// <param name="rejectInfo">Reject payload of the timeoff</param>
        public async Task<ServiceEntityResponse<TimeoffDetailsDto>> RejectTimeoffAsync(Guid id, TimeoffStatusUpdate rejectInfo)
        {
            try
            {
                var timeoffResponse = await GetEntityAsync(id, ApiRequester.Admin);
                if (!timeoffResponse.IsSuccessful)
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
                if (!approverResponse.IsSuccessful)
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
                {
                    throw new Exception(Resource.GetString(CoreResource.DatabaseIssue));
                }
                else if (approver.Data == null)
                {
                    _logger.LogError($"GetApprovalStatisticsAsync - User is not an approver ({userId})");    // TODO: Replace this
                    return new ServiceEntityResponse<TimeoffStatisticsDto>(new TimeoffStatisticsDto());
                }

                var statistics = new TimeoffStatisticsDto();
                var historyStatisticsResponse = await _apiApprovalHistoryService
                    .SearchApprovalStatisticsAsync(approver.Data.Id, ModuleCode.Timeoff);
                if (!historyStatisticsResponse.IsSuccessful)
                    throw new Exception(string.Join(", ", historyStatisticsResponse.Errors.Select(err => err.Message)));

                statistics.Approvals = historyStatisticsResponse.Data.Approvals;
                statistics.Rejections = historyStatisticsResponse.Data.Rejections;

                var forApprovalsResponse = await SearchTimeoffApprovalQueueAsync(
                    new TimeoffApprovalsCriteria(), new Paging());
                if (!forApprovalsResponse.IsSuccessful)
                    throw new Exception(string.Join(", ", forApprovalsResponse.Errors.Select(err => err.Message)));

                statistics.Pendings = forApprovalsResponse.Data
                    .Count(queue => queue.PendingApprover == PendingApproverType.Mine);
                statistics.PendingOthers = forApprovalsResponse.Data
                    .Count(queue => queue.PendingApprover != PendingApproverType.Mine);

                return new ServiceEntityResponse<TimeoffStatisticsDto>(statistics);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return MapApiErrorEntityResponse<TimeoffStatisticsDto>(exception.Message);
            }
        }

        public async Task<ServiceCollectionResponse<TimeoffReportResponseDto>> SearchTimeoffReportsAsync(
            TimeoffsCriteria criteria)
        {
            try
            {
                var historyCriteria = new ApprovalHistoriesCriteria()
                {
                    EntityStatuses = new[] { ApprovalStatus.WaitingForApproval, ApprovalStatus.Approved },
                    LatestHistoryOnly = true
                };
                var getHistoryResponse = await _apiApprovalHistoryService
                    .SearchEntitiesAsync(historyCriteria, new Paging());
                if (!getHistoryResponse.IsSuccessful)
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
    }
}
