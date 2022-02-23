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
using NodaTime;

namespace Coengineer.Portal.Administration.Domain
{
    public class ApprovalService : EntityServiceBase<AdministrationDbContext>, IApprovalService
    {
        private readonly IEventBus _eventBus;
        private readonly IDictionary<ApprovalAction, ApprovalStatus> _approvalActionStateMap;

        public ApprovalService(
            AdministrationDbContext context,
            IMapper mapper,
            IEventBus eventBus)
            : base(context, context.UserContext, mapper)
        {
            _eventBus = eventBus;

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
            var eventPayload = new ExecuteApprovalActionEvent()
            {
                ExecutorUserId = UserContext.UserId,
                Requests = request.Data,
                JobDataSummary = new JobSummaryDto()
                {
                    JobId = Guid.NewGuid(),
                    JobType = JobType.Approval,
                    ReferenceObject = request.ReferenceObject
                }
            };
            _eventBus.Publish(eventPayload);

            return await Task.Run(() => Response<JobSummaryDto>.Success(eventPayload.JobDataSummary));
        }

        public async Task<Response<ApprovalHistoryDto>> DispatchApprovalActionAsync(
            ApprovalActionRequestDto request,
            ApprovalActionOptionDto options = null)
        {
            // Set the applicable option from the outside caller
            var executorUserId = options?.ExecutorUserId ?? UserContext.UserId;
            var creationDate = options?.CreatedOn ?? Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);

            // Get approval history of the entity requested
            var approvalCriteria = new ApprovalHistoriesCriteria() { EntityIds = new List<Guid>() { request.EntityId } };
            var approvalQuery = new GetApprovalHistoriesQuery(
                DbContext, 
                new Request<ApprovalHistoriesCriteria>(approvalCriteria));
            var approvalResponse = await approvalQuery.ExecuteQueryAsync();
            if (approvalResponse.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = approvalResponse.ErrorMessage
                };
                return Response<ApprovalHistoryDto>.BadRequestError(error);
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
                    var updateCommand = new UpdateEntitiesCommand<ApprovalHistory>(
                        DbContext, latestHistory);
                    var updateResponse = await updateCommand.ExecuteAsync();
                    if (updateResponse.Failed)
                    {
                        var error = new Error()
                        {
                            Code = ErrorCode.DatabaseError,
                            Message = updateResponse.ErrorMessage
                        };
                        return Response<ApprovalHistoryDto>.BadRequestError(error);
                    }
                    var mappedRecord = Mapper.Map<ApprovalHistoryDto>(updateResponse.Data.FirstOrDefault());
                    return Response<ApprovalHistoryDto>.Success(mappedRecord);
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
            var creatorInfo = await GetUserAsync(requestModel.CreatorId);
            requestModel.CreatedBy = creatorInfo?.GenerateDisplayName();

            // Assign approver information in case the user is approver
            if (requestModel.ActionStatus != ApprovalAction.Draft)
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
            requestModel.UserId = latestHistory?.UserId ?? request.EntityUserId.Value;
            requestModel.EntityStatus = await GetNextApprovalStatusAsync(request, requestModel.UserId, latestBatchHistories);

            // Assign next approver to the history
            if (requestModel.EntityStatus == ApprovalStatus.WaitingForApproval)
            {
                var approvalProcessor = await GetNextApproverAsync(request, requestModel);
                requestModel.NextApproverId = approvalProcessor.NextApproverId;
                requestModel.NextApprover = approvalProcessor?.NextApprover;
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
            approvalHistoryDto = await CheckNextApprovalAndAutoApproval(approvalHistoryDto,
                requestModel, creationDate.Plus(Duration.FromSeconds(1)));

            return Response<ApprovalHistoryDto>.Success(approvalHistoryDto);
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

        public async Task<Response<List<ApprovalHistoryDto>>> GetApprovalHistoriesAsync(
            Request<ApprovalHistoriesCriteria> request)
        {
            var query = new GetApprovalHistoriesQuery(DbContext, request);
            var queryResult = await query.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = queryResult.ErrorMessage
                };
                return Response<List<ApprovalHistoryDto>>.BadRequestError(error);
            }

            var mappedResult = Mapper.Map<List<ApprovalHistoryDto>>(queryResult.Data);
            return Response<List<ApprovalHistoryDto>>.Success(mappedResult, queryResult.TotalCount);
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

            var query = new GetApprovalQueuesQuery(DbContext, request);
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

            var mappedResult = Mapper.Map<List<ApprovalQueueDto>>(queryResult.Data);
            return Response<List<ApprovalQueueDto>>.Success(mappedResult, queryResult.TotalCount);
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

        public async Task<Response<List<ApprovalHistoryDto>>> ClosePendingApprovalHistories(
            Guid userId,
            EntityType moduleCode)
        {
            // Get latest approval history with Waiting for Approval
            var approvalCriteria = new ApprovalHistoriesCriteria()
            {
                UserIds = new List<Guid>() { userId },
                ModuleCode = moduleCode,
                EntityStatuses = new List<ApprovalStatus>() { ApprovalStatus.WaitingForApproval },
                LatestHistoryOnly = true
            };
            var approvalQuery = new GetApprovalHistoriesQuery(
                DbContext,
                new Request<ApprovalHistoriesCriteria>(approvalCriteria));
            var queryResult = await approvalQuery.ExecuteQueryAsync();
            if (queryResult.Failed)
            {
                return Response<List<ApprovalHistoryDto>>.DatabaseRequestError(queryResult.ErrorMessage);
            }

            var creatorId = UserContext.UserId;
            var creatorName = UserContext.FullName;

            var requestModelList = new List<ApprovalHistory>();
            foreach (var entity in queryResult.Data)
            {
                // Up the BatchNumber to close the previous Waiting for Approval records
                var requestModel = new ApprovalHistory()
                {
                    ActionStatus = ApprovalAction.Draft,
                    BatchNumber = entity.BatchNumber + 1,
                    EntityId = entity.EntityId,
                    ModuleCode = entity.ModuleCode,
                    Comment = string.Empty,
                    CreatorId = creatorId,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                    CreatedBy = creatorName,
                    UserId = userId,
                    EntityStatus = ApprovalStatus.Drafted,
                };

                requestModelList.Add(requestModel);
            }

            // Create the approval history
            var createCommand = new CreateEntitiesCommand<ApprovalHistory>(
                DbContext, requestModelList.ToArray());
            var createResult = await createCommand.ExecuteAsync();
            if (createResult.Failed)
            {
                return Response<List<ApprovalHistoryDto>>.DatabaseRequestError(createResult.ErrorMessage);
            }

            var approvalHistoryDto = Mapper.Map<List<ApprovalHistoryDto>>(createResult.Data);
            return Response<List<ApprovalHistoryDto>>.Success(approvalHistoryDto);
        }

        private async Task<ApprovalHistoryDto> CheckNextApprovalAndAutoApproval(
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
                            EntityType = requestModel.ModuleCode,
                            EntityUserId = approvalHistoryDto.UserId,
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
                TargetForCreation = true,
                EntityParentId = request.EntityParentId,
            };
            var approvalProcessorQuery = new GetApprovalProcessorQuery(
                DbContext, approvalProcessorRequest);
            var approvalProcessorResult = await approvalProcessorQuery.ExecuteQueryAsync();
            return approvalProcessorResult.Data?.FirstOrDefault();
        }

        private async Task<ApprovalStatus> GetNextApprovalStatusAsync(
                    ApprovalActionRequestDto request,
                    Guid requesterUserId,
                    IEnumerable<ApprovalHistory> latestBatchHistories)
        {
            ApprovalPath approvalPath = null;

            var IsEntityApprovalPath = CommonUtility.GetEntityModuleApprovalPathTypes().Contains(request.EntityType);
            if (IsEntityApprovalPath)
            {
                var approvalPathCriteria = new EntityModuleApprovalPathsCriteria();
                approvalPathCriteria.EntityId = request.EntityParentId;
                approvalPathCriteria.ModuleType = request.EntityType;

                var approvalPathQuery = new GetEntityModuleApprovalPathsQuery(
                    DbContext,
                    new Request<EntityModuleApprovalPathsCriteria>(approvalPathCriteria));
                var approvalPaths = await approvalPathQuery.ExecuteQueryAsync();
                approvalPath = approvalPaths.Data?.FirstOrDefault()?.ApprovalPath;
            }
            else
            {
                var approvalPathCriteria = new UserModuleApprovalPathsCriteria();
                approvalPathCriteria.UserId = requesterUserId;
                approvalPathCriteria.EntityType = request.EntityType;

                var approvalPathQuery = new GetUserModuleApprovalPathsQuery(
                    DbContext,
                    new Request<UserModuleApprovalPathsCriteria>(approvalPathCriteria));
                var approvalPaths = await approvalPathQuery.ExecuteQueryAsync();
                approvalPath = approvalPaths.Data?.FirstOrDefault()?.ApprovalPath;
            }

            if (approvalPath == null)
            {
                // For Entity modules without Approval Path make it Drafted and have an error preventing for Submit.
                if (IsEntityApprovalPath) return ApprovalStatus.Drafted;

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
                return ApprovalStatus.WaitingForApproval;
            }
            return approvalState;
        }

        private async Task<ApprovalStatus> GetEntityNextApprovalStatusAsync(
            ApprovalActionRequestDto request,
            Guid requesterUserId,
            IEnumerable<ApprovalHistory> latestBatchHistories)
        {
            var approvalPathCriteria = new UserModuleApprovalPathsCriteria();
            approvalPathCriteria.UserId = requesterUserId;
            approvalPathCriteria.EntityType = request.EntityType;

            var approvalPathQuery = new GetUserModuleApprovalPathsQuery(
                DbContext,
                new Request<UserModuleApprovalPathsCriteria>(approvalPathCriteria));
            var approvalPaths = await approvalPathQuery.ExecuteQueryAsync();
            var approvalPath = approvalPaths.Data?.FirstOrDefault();
            if (approvalPath == null)
            {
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
            if (nextApprovalCount < approvalPath.ApprovalPath.ApprovalPathItems.Count() &&
                (request.Action == ApprovalAction.Submit || request.Action == ApprovalAction.Approve))
            {
                return ApprovalStatus.WaitingForApproval;
            }
            return approvalState;
        }

        private async Task<User> GetUserAsync(Guid? userId)
        {
            if (!userId.HasValue) { return null; }

            var userCriteria = new UsersCriteria() { Id = userId };
            var userQuery = new GetUsersQuery(DbContext,
                new Request<UsersCriteria>(userCriteria));
            var userResult = await userQuery.ExecuteQueryAsync();
            return userResult.Data?.FirstOrDefault();
        }

        private (bool, string) ValidateRequestAction(
                    ApprovalActionRequestDto request,
                    IEnumerable<ApprovalHistory> histories,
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
    }
}
