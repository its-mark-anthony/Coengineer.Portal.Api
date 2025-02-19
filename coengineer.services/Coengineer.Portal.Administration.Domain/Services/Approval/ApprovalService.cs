using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.EventBus;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NodaTime;

namespace Coengineer.Portal.Administration.Domain
{
    public class ApprovalService : EntityServiceBase<AdministrationDbContext>, IApprovalService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IEventBus _eventBus;
        private readonly IDictionary<ApprovalAction, ApprovalStatus> _approvalActionStateMap;

        private readonly IApprovalPathService _approvalPathService;

        private readonly IUserListQuery _userQuery;
        private readonly IApproverListQuery _approverListQuery;
        private readonly IEntityModuleApprovalPathListQuery _entityModuleApprovalPathQuery;
        private readonly IApprovalHistoryListQuery _approvalHistoryListQuery;
        private readonly IApprovalApproversStatusQuery approvalApproversStatusQuery;

        private readonly IApprovalHistoryPendingCloseCommand _approvalHistoryPendingCloseCommand;
        private readonly IApprovalStatusCreateCmd approvalStatusCreateCmd;

        public ApprovalService(
            AdministrationDbContext context,
            IServiceProvider serviceProvider,
            IMapper mapper,
            IEventBus eventBus,
            ILogger<ApprovalService> logger,

            IApprovalPathService approvalPathService,

            IUserListQuery userQuery,
            IApproverListQuery approverListQuery,
            IEntityModuleApprovalPathListQuery entityModuleApprovalPathQuery,
            IApprovalHistoryListQuery approvalHistoryListQuery,
            IApprovalApproversStatusQuery approvalApproversStatusQuery,

            IApprovalHistoryPendingCloseCommand approvalHistoryPendingCloseCommand,
            IApprovalStatusCreateCmd approvalStatusCreateCmd)
            : base(context, context.UserContext, mapper, logger)
        {
            _serviceProvider = serviceProvider;
            _eventBus = eventBus;

            _approvalPathService = approvalPathService;

            _userQuery = userQuery;
            _approverListQuery = approverListQuery;
            _entityModuleApprovalPathQuery = entityModuleApprovalPathQuery;
            _approvalHistoryListQuery = approvalHistoryListQuery;
            this.approvalApproversStatusQuery = approvalApproversStatusQuery;

            _approvalHistoryPendingCloseCommand = approvalHistoryPendingCloseCommand;
            this.approvalStatusCreateCmd = approvalStatusCreateCmd;

            _approvalActionStateMap = new Dictionary<ApprovalAction, ApprovalStatus>()
            {
                { ApprovalAction.Draft, ApprovalStatus.Drafted },
                { ApprovalAction.Submit, ApprovalStatus.WaitingForApproval },
                { ApprovalAction.Cancel, ApprovalStatus.Cancelled },
                { ApprovalAction.Reject, ApprovalStatus.Rejected },
                { ApprovalAction.Reopen, ApprovalStatus.Reopened },
                { ApprovalAction.Approve, ApprovalStatus.Approved }
            };
        }

        public async Task<Response<JobSummaryDto>> DispatchApprovalActionsAsync(ApprovalActionRequestsDto request)
        {
            try
            {
                // Validate Action of Approval Path
                request.Data.ToList()
                    .ForEach(data => ValidateActionByEntity(data.EntityType, data.Action));

                var eventPayload = new ExecuteApprovalActionEvent()
                {
                    ExecutorEmail = UserContext.Email,
                    CompanyId = UserContext.CompanyId,
                    Requests = request.Data,
                    JobDataSummary = new JobSummaryDto()
                    {
                        JobId = Guid.NewGuid(),
                        JobType = JobType.Approval,
                        ReferenceObject = request.ReferenceObject
                    }
                };
                _eventBus.Publish(eventPayload);

                return Response<JobSummaryDto>.Success(eventPayload.JobDataSummary);
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return Response<JobSummaryDto>.BadRequestError(exception.Message);
            }
        }

        public async Task<Response<ApprovalHistoryDto>> DispatchApprovalActionByUserAsync(
            ApprovalActionRequestDto request)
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
                await ValidateEntityApprovalPath(request.EntityReferenceId, request.EntityType);

                // Check if the entity is auto approved
                var isAutoApproved = await CheckAutoApproveEntityAsync(request);

                var creatorInfo = await GetUserAsync(null, UserContext.Email);

                return await DispatchApprovalActionAsync(request, new ApprovalActionOptionDto
                {
                    ExecutorUserId = creatorInfo?.Id ?? UserContext.UserId,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    IsAutoApproved = isAutoApproved
                });
            }
            catch (Exception exception)
            {
                Logger.LogError(exception.Message);
                return Response<ApprovalHistoryDto>.BadRequestError(exception.Message);
            }
        }

        public async Task<Response<ApprovalHistoryDto>> DispatchApprovalActionAsync(
            ApprovalActionRequestDto request,
            ApprovalActionOptionDto options = null)
        {
            // Set the applicable option from the outside caller
            var executorUserId = options?.ExecutorUserId ?? UserContext.UserId;
            var creationDate = options?.CreatedOn ?? Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);

            // Get approval history of the entity requested
            var approvalResponse = await GetApprovalHistories(request.EntityId);
            if (approvalResponse.Failed)
            {
                return Response<ApprovalHistoryDto>.BadRequestError(approvalResponse.Errors.ToArray());
            }

            // Execute Update of approval history based on actual status
            var latestHistory = approvalResponse.Data
                .OrderByDescending(entity => entity.CreatedOn)
                .OrderByDescending(entity => entity.BatchNumber)
                .FirstOrDefault();

            var latestBatchNo = latestHistory?.BatchNumber ?? 0;

            var latestBatchHistories = approvalResponse.Data
                .Where(entity => entity.BatchNumber == latestBatchNo)
                .OrderByDescending(entity => entity.CreatedOn)
                .AsEnumerable();

            var latestEntityStatus = latestHistory?.EntityStatus ?? ApprovalStatus.None;

            // Update the corresponding entity based on current status
            if (!approvalResponse.Data.IsNullOrEmpty())
            {
                var requestForDraftUpdate = request.Action == ApprovalAction.Draft
                    && latestHistory.EntityStatus == ApprovalStatus.Drafted;

                var requestForSubmitUpdate = request.Action == ApprovalAction.Submit
                    && latestHistory.EntityStatus == ApprovalStatus.WaitingForApproval;

                // The approval history will only be subject for update once there are
                // no process taken yet on Approvals
                var subjectForUpdate = latestBatchHistories.Count() <= 2;
                if (subjectForUpdate && (requestForDraftUpdate || requestForSubmitUpdate))
                {
                    latestHistory.Comment = request.Comment;
                    return await UpdateCommentApprovalHistory(latestHistory);
                }
            }

            // Validate Action on request
            var (isRequestValid, errorMessage) = ValidateRequestAction(
                request, latestBatchHistories, executorUserId);
            if (!isRequestValid)
            {
                var error = new Error()
                {
                    Code = ErrorCode.InvalidRequest,
                    Message = errorMessage
                };
                return Response<ApprovalHistoryDto>.BadRequestError(error);
            }

            // Execute Approval History Creation. Also we want to consider the Draft status to increment the batch number
            // However, if we want to include the submit, because sometimes the user reopened the entity.
            // We need to check the previous state if its not submitted.
            var requestModel = Mapper.Map<ApprovalHistory>(request);
            requestModel.BatchNumber = request.Action == ApprovalAction.Draft ||
                (request.Action == ApprovalAction.Submit && latestHistory?.EntityStatus != ApprovalStatus.Drafted) ?
                latestBatchNo + 1 : latestBatchNo;

            // Assign creation information
            requestModel.CreatorId = request.EntityUserId.HasValue ? request.EntityUserId : executorUserId;
            requestModel.CreatedOn = creationDate;
            var creatorInfo = await GetUserAsync(requestModel.CreatorId, null);
            requestModel.CreatedBy = creatorInfo?.FullName;
            requestModel.UserId = latestHistory?.UserId ?? request.EntityUserId.Value;

            // Assign approver information in case the user is approver
            if (requestModel.ActionStatus != ApprovalAction.Draft)
            {
                if (requestModel.UserId != executorUserId && requestModel.ActionStatus != ApprovalAction.Submit)
                {
                    var approverCriteria = new ApproversCriteria() { UserId = executorUserId };
                    var approverQuery = new GetApproversQuery(
                        DbContext,
                        new Request<ApproversCriteria>(approverCriteria));
                    var approverResult = await approverQuery.ExecuteQueryAsync();

                    // TODO(apascual): Check this out, sometimes the approver submit and reopen the entity
                    // in that case this approverId works, however, in case the user submit and reopens it.
                    // this approverid should be null, meaning to say, we cannot depend on this.
                    requestModel.ApproverId = approverResult.Data.FirstOrDefault()?.Id;
                }
            }

            // Main Status
            // Check if the entity is auto approved
            if (request.Action == ApprovalAction.Submit && options != null &&
                options.IsAutoApproved.HasValue && options.IsAutoApproved.Value)
                requestModel.EntityStatus = ApprovalStatus.Approved;
            else
                requestModel.EntityStatus = await GetNextApprovalStatusAsync(request, requestModel.UserId, latestBatchHistories);

            requestModel.EntityReferenceId = latestHistory?.EntityReferenceId ??
                (request.IsUnderEntityApprovalPath ? request.EntityReferenceId : requestModel.UserId);

            // Assign next approver to the history
            if (requestModel.EntityStatus == ApprovalStatus.WaitingForApproval)
            {
                var approvalProcessor = await GetNextApproverAsync(request, requestModel);
                requestModel.NextApproverId = approvalProcessor.NextApproverId;
                requestModel.NextApprover = approvalProcessor?.NextApprover;
                var subStatus = approvalProcessor.NextApproverSubStatus;

                if (request.ApproverSubStatusId.HasValue)
                {
                    var approverSubStatus = await GetApproverSubStatusById(request.ApproverSubStatusId.Value);
                    if (!string.IsNullOrEmpty(approverSubStatus)) subStatus = approverSubStatus;
                }

                if (!string.IsNullOrEmpty(subStatus))
                {
                    requestModel.ApprovalStatuses = new List<ApprovalHistoryStatus>() {
                        new()
                        {
                            SubStatus = subStatus,
                            CreatorId = creatorInfo?.Id,
                            CreatedBy = creatorInfo?.FullName,
                            CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                        }
                    };
                }

            }

            // Create the approval history
            var createCommand = new CreateEntitiesCommand<ApprovalHistory>(
                DbContext, requestModel);
            var createResult = await createCommand.ExecuteAsync();
            if (createResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = createResult.ErrorMessage
                };
                return Response<ApprovalHistoryDto>.BadRequestError(error);
            }
            var approvalHistoryDto = Mapper.Map<ApprovalHistoryDto>(createResult.Data?.FirstOrDefault());

            // Check Next Approval and Do Auto Approval upon user is next approver
            approvalHistoryDto = await ExecuteAutoApprovalProcess(approvalHistoryDto,
                requestModel, creationDate.Plus(Duration.FromSeconds(1)));

            return Response<ApprovalHistoryDto>.Success(approvalHistoryDto);
        }

        public async Task<Response<IdResponseDto>> PatchApprovalStatusAsync(Guid id, ApprovalStatusPatchDto payload)
        {
            try
            {
                var approvalHistory = await approvalStatusCreateCmd
                    .ExecuteAsync(new ApprovalStatusCreateCommandModel
                    {
                        ApprovalHistoryId = id,
                        ApprovalStatusPatch = payload
                    });
                var idDto = approvalStatusCreateCmd.GetResult();

                return Response<IdResponseDto>.Success(idDto);
            }
            catch (DatabaseAccessException ex)
            {
                Logger.LogError(ex.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(ex.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error on creating approval status.");
                return Response<IdResponseDto>.BadRequestError("Error on creating approval status.");
            }
        }

        public async Task<Response<List<ApproverDto>>> GetApproversAsync(Request<ApproversCriteria> request)
        {
            var approverQuery = new GetApproversQuery(DbContext, request);
            var approverResult = await approverQuery.ExecuteQueryAsync();
            if (approverResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approverResult.ErrorMessage
                };
                return Response<List<ApproverDto>>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<List<ApproverDto>>(approverResult.Data);
            return Response<List<ApproverDto>>.Success(mappedResult, approverResult.TotalCount);
        }

        public async Task<Response<List<ApprovalHistoryDto>>> GetApprovalHistoriesAsync(ApprovalHistoriesCriteria criteria)
        {
            try
            {
                var listing = Mapper.Map<ApprovalHistoryListCriteria>(criteria);
                var approvalHistory = await _approvalHistoryListQuery.GetQuery(listing).ToListAsync();
                var totalCount = _approvalHistoryListQuery.GetTotalCount();

                return Response<List<ApprovalHistoryDto>>.Success(approvalHistory, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<List<ApprovalHistoryDto>>.BadRequestError(
                    $"Error while retrieving approval histories.");
            }
        }

        public async Task<Response<List<ApprovalStatusDto>>> GetApprovalStatusesAsync(ApprovalStatusesRequestDto request)
        {
            var query = new GetApprovalStatusesQuery(DbContext, request);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<ApprovalStatusDto>>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<List<ApprovalStatusDto>>(queryResult.Data);
            return Response<List<ApprovalStatusDto>>.Success(mappedResult, queryResult.TotalCount);
        }

        public async Task<Response<ApprovalStatusDto>> GetApprovalStatusAsync(ApprovalStatusRequestDto request)
        {
            var queryRequest = new ApprovalStatusesRequestDto()
            {
                Data = new List<ApprovalStatusRequestDto>()
                {
                    request
                }
            };
            var query = new GetApprovalStatusesQuery(DbContext, queryRequest);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<ApprovalStatusDto>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<ApprovalStatusDto>(queryResult.Data?.FirstOrDefault());
            return Response<ApprovalStatusDto>.Success(mappedResult, queryResult.TotalCount);
        }

        public async Task<Response<List<ApprovalQueueDto>>> GetApprovalQueueAsync(Request<ApprovalQueueCriteria> request)
        {
            // Assign the associated approver user id
            request.Criteria.ApproverUserId = request.Criteria.ApproverUserId ?? UserContext.UserId;

            var query = new GetApprovalQueuesQuery(DbContext, request, approvalApproversStatusQuery);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<ApprovalQueueDto>>.BadRequestError(error);
            }

            var approvalQueues = Mapper.Map<List<ApprovalQueueDto>>(queryResult.Data);
            // Group records to get the benefit of its performance
            var approvalResources = new List<EntityBaseDto>();
            var entityRecordGroups = approvalQueues
                ?.GroupBy(entity => entity.EntityType)
                ?.ToList();

            // TODO: Needs to update because it's taking much time than usual.

            entityRecordGroups?.ForEach(group =>
            {
                var entityRecordIds = group.Select(entity => entity.EntityId).ToList();
                var approvalFactory = ApprovalEntityCreator
                    .InitializeFactories(_serviceProvider)
                    .GetApprovalEntity(group.Key);
                var obtainedRecords = approvalFactory
                    .GetEntitiesAsync<EntityBaseDto>(entityRecordIds, request.Criteria.IncludeOthersApproval)
                    .Result;
                approvalResources.AddRange(obtainedRecords);
            });

            // Update the corresponding reference of the approval queue object
            if (!approvalResources.IsNullOrEmpty())
            {
                approvalQueues.ForEach(dataRecord =>
                {
                    dataRecord.EntityObject = approvalResources.Find(entity => entity.Id == dataRecord.EntityId);
                });
            }

            return Response<List<ApprovalQueueDto>>.Success(approvalQueues, queryResult.TotalCount);
        }

        public async Task<Response<ApprovalStatisticsDto>> GetApprovalStatistics(ApprovalStatisticsRequestDto request)
        {
            var query = new GetApprovalStatisticsQuery(DbContext, request);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<ApprovalStatisticsDto>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<ApprovalStatisticsDto>(queryResult.Data?.FirstOrDefault());
            return Response<ApprovalStatisticsDto>.Success(mappedResult, queryResult.TotalCount);
        }

        public async Task<Response<bool>> ClosePendingApprovalHistoriesAsync(
            Guid userId,
            EntityType targetEntityType)
        {
            try
            {
                await _approvalHistoryPendingCloseCommand.ExecuteAsync(new ApprovalHistoryPendingCloseCommandModel
                {
                    UserId = userId,
                    TargetEntityType = targetEntityType
                });

                return Response<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<bool>.BadRequestError(
                    $"Error while closing pending histories for User Id: {userId} " +
                    $"with entity type of {Enum.GetName(targetEntityType)}.");
            }
        }

        public async Task<Response<List<ApproverSubStatusesDto>>> GetApproversStatusesAsync(Guid id, ApprovalStatusFilterDto filter)
        {
            try
            {
                var approvalStatuses = await approvalApproversStatusQuery
                    .GetQuery(new ApprovalApproversStatusQueryFilter
                    {
                        ApprovalHistoryId = id,
                        TargetEntityType = filter.EntityType,
                    }).ToListAsync();

                var totalCount = approvalApproversStatusQuery.GetTotalCount();

                return Response<List<ApproverSubStatusesDto>>.Success(approvalStatuses, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error on retreiving current approver's sub statuses.");
                return Response<List<ApproverSubStatusesDto>>.BadRequestError("Error on retreiving current approver's sub statuses.");
            }
        }

        private async Task<ApprovalHistoryDto> ExecuteAutoApprovalProcess(
            ApprovalHistoryDto approvalHistoryDto,
            ApprovalHistory requestModel,
            Instant creationDate)
        {
            if ((requestModel.ActionStatus != ApprovalAction.Submit &&
                 requestModel.ActionStatus != ApprovalAction.Approve) ||
                 Equals(requestModel.NextApproverId, null))
                return approvalHistoryDto;

            // Check if current timesheet users is an approver.
            var approverCriteria = new ApproversCriteria() { UserId = requestModel.UserId };
            var approverQuery = new GetApproversQuery(
                DbContext,
                new Request<ApproversCriteria>(approverCriteria));
            var approverResult = await approverQuery.ExecuteQueryAsync();
            if (approverResult.Succeeded && !approverResult.Data.IsNullOrEmpty())
            {
                // Check if Next Approver is same as the User's Approver
                if (Equals(approverResult.Data?.FirstOrDefault().Id, requestModel.NextApproverId))
                {
                    var autoApprove = await DispatchApprovalActionAsync(
                        new ApprovalActionRequestDto()
                        {
                            Action = ApprovalAction.Approve,
                            Comment = ApiConstants.AutoApproveComment,
                            EntityId = approvalHistoryDto.EntityId,
                            EntityType = requestModel.TargetEntityType,
                            EntityUserId = approvalHistoryDto.UserId,
                            EntityReferenceId = requestModel.EntityReferenceId,
                        },
                        new ApprovalActionOptionDto()
                        {
                            ExecutorUserId = approvalHistoryDto.UserId,
                            CreatedOn = creationDate.Plus(Duration.FromSeconds(1))
                        });

                    return autoApprove.Data;
                }
            }

            return approvalHistoryDto;
        }

        #region Approval Processor Method
        private async Task<ApprovalProcessor> GetNextApproverAsync(ApprovalActionRequestDto request, ApprovalHistory latestHistory)
        {
            var approvalProcessorRequest = new ApprovalProcessorRequest()
            {
                ApprovalHistory = latestHistory,
                EntityReferenceId = request.EntityReferenceId ?? latestHistory.EntityReferenceId ?? Guid.Empty,
            };
            var approvalProcessorQuery = new GetApprovalProcessorQuery(
                DbContext, approvalProcessorRequest);
            var approvalProcessorResult = await approvalProcessorQuery.ExecuteQueryAsync();
            return approvalProcessorResult.Data?.FirstOrDefault();
        }

        private async Task<ApprovalStatus> GetNextApprovalStatusAsync(
                    ApprovalActionRequestDto request,
                    Guid requesterUserId,
                    IEnumerable<ApprovalHistoryDto> latestBatchHistories)
        {
            var approvalPath = await GetModuleApprovalPath(request);
            if (approvalPath == null)
            {
                // For Entity modules without Approval Path make it Drafted and have an error preventing for Submit.
                if (request.IsUnderEntityApprovalPath)
                    return ApprovalStatus.Drafted;
                else
                {
                    // Check when User is an Approver
                    var isAnApprover = await IsUserAnApprover(requesterUserId);
                    if (!isAnApprover) { return ApprovalStatus.Drafted; }
                }

                // The status of the entity is auto approved once there are no
                // assigned approval path to them.
                return request.Action == ApprovalAction.Draft ?
                        ApprovalStatus.WaitingForApproval : ApprovalStatus.Approved;
            }

            // Get the associated approval action count based on approvers
            var approvalHistoryCount = latestBatchHistories
                .Where(history => history.ActionStatus == ApprovalAction.Approve)
                .Count();

            // We need to determine the status of entity based on approval histories
            // because currently, the bypass approver should bypass all approvers inidividually.
            // In addition, once the action take from user is Submit or Approve, the entity is subject
            // for juding the approval status. Otherwise, just change directly the status based on provided map table.
            _approvalActionStateMap.TryGetValue(request.Action, out var approvalState);
            var nextApprovalCount = (approvalHistoryCount + 1);
            if (nextApprovalCount < approvalPath.ApprovalPathItems.Count() &&
                (request.Action == ApprovalAction.Submit || request.Action == ApprovalAction.Approve))
            {
                var approvalPathItem = approvalPath.ApprovalPathItems.ElementAt(approvalHistoryCount);
                return ApprovalStatus.WaitingForApproval;
            }
            return approvalState;
        }

        private async Task<UserDto> GetUserAsync(Guid? userId, string email)
        {
            try
            {
                if (!userId.HasValue && string.IsNullOrEmpty(email))
                    return null;

                var queryFilter = new UserListCriteria
                {
                    Id = userId,
                    IgnoreCaseEmail = email
                };
                var userResult = await _userQuery
                    .GetQuery(queryFilter)
                    .FirstOrDefaultAsync();

                return userResult;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private async Task<bool> IsUserAnApprover(Guid userId)
        {
            bool isUserAnApprover = false;
            try
            {
                var userResult = await Task.Run(() => _approverListQuery
                    .GetQuery(new ApprovalListCriteria() { UserId = userId }).FirstOrDefault());
                if (userResult != null)
                    isUserAnApprover = true;

                return isUserAnApprover;
            }
            catch (Exception)
            {
                return isUserAnApprover;
            }
        }

        private async Task<ApprovalPathDetailsDto> GetModuleApprovalPath(ApprovalActionRequestDto request)
        {
            try
            {
                var approvalPathCriteria = new EntityModuleApprovalPathListCriteria
                {
                    EntityId = request.EntityReferenceId,
                    TargetEntityType = request.EntityType
                };
                var approvalPathQuery = await _entityModuleApprovalPathQuery
                    .GetQuery(approvalPathCriteria)
                    .FirstOrDefaultAsync();
                return approvalPathQuery?.ApprovalPath;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private (bool, string) ValidateRequestAction(
                    ApprovalActionRequestDto request,
                    IEnumerable<ApprovalHistoryDto> histories,
                    Guid? executorUserId)
        {
            var latestHistory = histories
                .OrderByDescending(entity => entity.CreatedOn)
                .FirstOrDefault();

            // Validate action when there are no history created yet.
            if (latestHistory == null)
            {
                if (request.Action == ApprovalAction.Draft && !request.EntityUserId.HasValue)
                {
                    return (false, Resource.GetString(CoreResource.InvalidApprovalRequestActionOnUser));
                }

                return request.Action == ApprovalAction.Draft ?
                    (true, string.Empty) :
                    (false, Resource.GetString(CoreResource.InvalidApprovalRequestActionOnEmpty, request.Action.ToString()));
            }

            // Validate Submit Action
            // TODO(apascual): Commented this out in favor of this issue CE20025-411. But make sure the creation date is correct based on event
            //if (request.Action == ApprovalAction.Submit && latestHistory.EntityStatus != ApprovalStatus.Drafted)
            //{
            //    return (false, Resource.GetString(CoreResource.InvalidApprovalRequestActionOnSubmit));
            //}

            // Validate Approve Action
            if (request.Action == ApprovalAction.Approve)
            {
                // Validate if user is a approver when action is Approve
                var approverRequest = new ApproversCriteria() { UserId = executorUserId };
                var approverQuery = new GetApproversQuery(
                    DbContext,
                    new Request<ApproversCriteria>(approverRequest));
                var approverResult = approverQuery.ExecuteQueryAsync().Result;
                if (approverResult.Data.IsNullOrEmpty())
                {
                    return (false, Resource.GetString(CoreResource.InvalidApprovalRequestActionOnNonApprover));
                }

                // Validate if entity can be approved when the status if already approved
                if (latestHistory.EntityStatus == ApprovalStatus.Approved)
                {
                    return (false, Resource.GetString(CoreResource.InvalidApprovalRequestActionOnApprovedEntity));
                }
                return (true, string.Empty);
            }

            // Validate Draft Actions, since draft can execute multiple times
            if (request.Action == ApprovalAction.Draft)
            {
                if (latestHistory.EntityStatus != ApprovalStatus.Reopened &&
                    latestHistory.EntityStatus != ApprovalStatus.Drafted)
                {
                    return (false, Resource.GetString(CoreResource.InvalidApprovalRequestActionOnDraft));
                }
                return (true, string.Empty);
            }

            // Validate all applicable request that cannot be duplicated
            return request.Action != latestHistory.ActionStatus ?
                (true, string.Empty) :
                (false, Resource.GetString(CoreResource.InvalidApprovalRequestActionOnSimilarState, request.Action.ToString()));
        }
        #endregion

        private async Task<Response<List<ApprovalHistoryDto>>> GetApprovalHistories(Guid entityId)
        {
            try
            {
                var approvalHistories = await _approvalHistoryListQuery
                    .GetQuery(new ApprovalHistoryListCriteria() { EntityIds = new List<Guid>() { entityId } })
                    .ToListAsync();
                var totalCount = _approvalHistoryListQuery.GetTotalCount();

                return Response<List<ApprovalHistoryDto>>.Success(approvalHistories, totalCount);
            }
            catch (Exception ex)
            {
                return Response<List<ApprovalHistoryDto>>.DatabaseRequestError(ex.Message);
            }
        }

        private async Task<Response<ApprovalHistoryDto>> UpdateCommentApprovalHistory(ApprovalHistoryDto approvalHistory)
        {
            try
            {
                var patchResponse = await ApplyPatchAsync<ApprovalHistory>(
                    approvalHistory.Id,
                    new ApprovalHistoryPatchDto { Comment = approvalHistory.Comment });
                if (!patchResponse.Succeeded)
                    return Response<ApprovalHistoryDto>.UnprocessableEntityError($"Error on Approval History update.");

                return Response<ApprovalHistoryDto>.Success(approvalHistory);
            }
            catch (Exception ex)
            {
                return Response<ApprovalHistoryDto>.DatabaseRequestError(ex.Message);
            }
        }

        private async Task ValidateEntityApprovalPath(Guid? entityId, EntityType entityType)
        {
            if (!entityId.HasValue)
                throw new Exception(Resource.GetString(CoreResource.InvalidApprovalRequestActionOnSubmit));

            var criteria = new EntityModuleApprovalPathsCriteriaDto()
            {
                EntityId = entityId,
                TargetEntityType = entityType
            };
            var response = await _approvalPathService.GetEntityApprovalPathsAsync(criteria);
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
                .InitializeFactories(_serviceProvider)
                .GetApprovalEntity(entityType);
            return await approvalFactory.GetEntityReferenceId(entityId.Value);
        }

        private async Task ValidateEntityData(Guid? entityId, EntityType entityType)
        {
            if (!entityId.HasValue)
                throw new Exception(Resource.GetString(CoreResource.InvalidApprovalRequestActionOnSubmit));

            var approvalFactory = ApprovalEntityCreator
                .InitializeFactories(_serviceProvider)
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

        private async Task<string> GetApproverSubStatusById(Guid approverSubStatusId)
        {
            try
            {
                var approverSubStatus = await approvalApproversStatusQuery
                    .GetQuery(new ApprovalApproversStatusQueryFilter
                    {
                        ApproverSubStatusId = approverSubStatusId,
                    }).FirstOrDefaultAsync();

                return approverSubStatus?.SubStatus;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private async Task<bool> CheckAutoApproveEntityAsync(ApprovalActionRequestDto request)
        {
            var approvalFactory = ApprovalEntityCreator
                .InitializeFactories(_serviceProvider)
                .GetApprovalEntity(request.EntityType);
            var thresholdInfo = await approvalFactory.CheckEntityAutoApproveAsync(request.EntityId);
            if (thresholdInfo != null && thresholdInfo.ThresholdAmount >= thresholdInfo.TotalAmount)
            {
                request.Comment = $"{request.EntityType} threshold of {thresholdInfo.ThresholdAmount} validation passed." +
                    $"therefore it is auto approved.";
                return true;
            }

            return false;
        }
    }
}