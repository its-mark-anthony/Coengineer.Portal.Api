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
using Microsoft.Extensions.Logging;
using NodaTime;

namespace Coengineer.Portal.Administration.Domain
{
    public class ExecuteApprovalActionEventHandler : IIntegrationEventHandler<ExecuteApprovalActionEvent>
    {
        private readonly IMapper _mapper;
        private readonly IEventBus _eventBus;
        private readonly AdministrationDbContext _context;
        private readonly ILogger<ExecuteApprovalActionEventHandler> _logger;
        private readonly IDictionary<ApprovalAction, ApprovalStatus> _approvalActionStateMap;

        public ExecuteApprovalActionEventHandler(
            AdministrationDbContext context,
            IEventBus eventBus,
            ILogger<ExecuteApprovalActionEventHandler> logger,
            IMapper mapper)
        {
            _context = context;
            _eventBus = eventBus;
            _logger = logger;
            _mapper = mapper;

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

        public async Task Handle(ExecuteApprovalActionEvent @event)
        {
            // Get Executor user information
            var userCriteria = new UsersCriteria() { Id = @event.ExecutorUserId };
            var userQuery = new GetUsersQuery(_context, new Request<UsersCriteria>(userCriteria));
            var userResult = await userQuery.ExecuteQueryAsync();
            if (userResult.Failed || userResult.Data.IsNullOrEmpty())
            {
                return;
            }
            var userExecutor = userResult.Data.FirstOrDefault();

            // Execute Corresponding Job
            var jobProcess = JobFactoryManager
                .InitializeFactories(_eventBus)
                .GetJobFactory(@event.JobDataSummary.Type, @event.JobDataSummary.Id)
                .UpdateReferenceObject(@event.JobDataSummary.ReferenceObject)
                .UpdateUserInfo(userExecutor.Id, userExecutor.GenerateDisplayName())
                .UpdateCompanyId(userExecutor.CompanyId.Value);

            jobProcess.NotifyJobStart();

            // Process each record on approval action based on approval status
            var eventIdAlreadyInUsed = false;
            var requestList = @event.Requests.ToList();

            foreach (var request in requestList)
            {
                // Generate task for this job
                var taskProcessor = jobProcess
                    .GenerateTaskProcessor()
                    .SetStatus(JobStatus.InProgress)
                    .SetResourceId(request.EntityId);

                // Get approval history of the entity requested
                var approvalCriteria = new ApprovalHistoriesCriteria() { EntityIds = new List<Guid>() { request.EntityId } };
                var approvalQuery = new GetApprovalHistoriesQuery(_context, new Request<ApprovalHistoriesCriteria>(approvalCriteria));
                var approvalResponse = await approvalQuery.ExecuteQueryAsync();
                if (approvalResponse.Failed)
                {
                    _logger.LogError(approvalResponse.ErrorMessage);
                    taskProcessor
                        .SetStatus(JobStatus.Failed)
                        .SetInformation(approvalResponse.ErrorMessage);
                    continue;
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
                    var subjectForUpdate = latestBatchHistories.Count() == 1;

                    if (subjectForUpdate && (requestForDraftUpdate || requestForSubmitUpdate))
                    {
                        latestHistory.Comment = request.Comment;
                        var updateCommand = new UpdateEntitiesCommand<ApprovalHistory>(_context, latestHistory);
                        var updateResponse = await updateCommand.ExecuteAsync();
                        if (updateResponse.Failed)
                        {
                            _logger.LogError(updateResponse.ErrorMessage);
                            taskProcessor
                                .SetStatus(JobStatus.Failed)
                                .SetInformation(updateResponse.ErrorMessage);
                        }
                        taskProcessor
                            .SetStatus(JobStatus.Completed)
                            .SetResourceObject(updateResponse.Data.FirstOrDefault());
                        continue;
                    }
                }

                // Validate Action on request
                var (isRequestValid, errorMessage) = ValidateRequestAction(
                    request, latestBatchHistories, userExecutor.Id);
                if (!isRequestValid)
                {
                    _logger.LogError(errorMessage);
                    taskProcessor
                        .SetStatus(JobStatus.Failed)
                        .SetInformation(errorMessage);
                    continue;
                }

                // Execute Approval History Creation. Also we want to consider the Draft status to increment the batch number
                // However, if we want to include the submit, because sometimes the user reopened the entity.
                // We need to check the previous state if its not submitted.
                var requestModel = _mapper.Map<ApprovalHistory>(request);
                requestModel.Id = eventIdAlreadyInUsed ? Guid.NewGuid() : @event.Id;
                requestModel.BatchNumber = request.Action == ApprovalAction.Draft ||
                    (request.Action == ApprovalAction.Submit && latestHistory?.EntityStatus != ApprovalStatus.Drafted) ?
                    latestBatchNo + 1 : latestBatchNo;

                // Assign creation information
                requestModel.CreatorId = request.EntityUserId.HasValue ? request.EntityUserId : userExecutor.Id;
                requestModel.CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);
                var creatorInfo = await GetUserAsync(requestModel.CreatorId);
                requestModel.CreatedBy = creatorInfo?.GenerateDisplayName();

                // Assign approver information in case the user is approver
                if (requestModel.ActionStatus != ApprovalAction.Draft)
                {
                    var approverCriteria = new ApproversCriteria() { UserId = userExecutor.Id };
                    var approverQuery = new GetApproversQuery(_context, new Request<ApproversCriteria>(approverCriteria));
                    var approverResult = await approverQuery.ExecuteQueryAsync();

                    // TODO(apascual): Check this out, sometimes the approver submit and reopen the entity
                    // in that case this approverId works, however, in case the user submit and reopens it.
                    // this approverid should be null, meaning to say, we cannot depend on this.
                    requestModel.ApproverId = approverResult.Data.FirstOrDefault()?.Id;
                }
                requestModel.UserId = latestHistory?.UserId ?? request.EntityUserId.Value;
                requestModel.EntityStatus = await GetNextApprovalStatusAsync(request, requestModel.UserId, latestBatchHistories);

                // Assign next approver to the history
                if (requestModel.EntityStatus == ApprovalStatus.WaitingForApproval) {
                    var approvalProcessor = await GetNextApproverAsync(requestModel);
                    requestModel.NextApproverId = approvalProcessor.NextApproverId;
                    requestModel.NextApprover = approvalProcessor?.NextApprover;
                }

                var createCommand = new CreateEntitiesCommand<ApprovalHistory>(_context, requestModel);
                var createResult = await createCommand.ExecuteAsync();
                if (createResult.Failed)
                {
                    _logger.LogError(createResult.ErrorMessage);
                    taskProcessor
                        .SetStatus(JobStatus.Failed)
                        .SetInformation(createResult.ErrorMessage);
                    continue;
                }

                taskProcessor
                    .SetStatus(JobStatus.Completed)
                    .SetResourceObject(createResult.Data.FirstOrDefault());
                eventIdAlreadyInUsed = true;
            }
            jobProcess.NotifyJobCompletion();
        }

        public async Task<bool> Validate(ExecuteApprovalActionEvent @event)
        {
            var userContext = await UserContext.GetInstanceAsync();
            if (userContext.UserId == Guid.Empty)
            {
                return false;
            }

            // Validate if the event was already dispatched or already created
            var queryRequest = new Request<ApprovalHistoriesCriteria>(
                new ApprovalHistoriesCriteria()
                {
                    Id = @event.Id
                });
            var queryPayload = new GetApprovalHistoriesQuery(_context, queryRequest);
            var queryResult = await queryPayload.ExecuteQueryAsync();
            var valueFound = queryResult?.Data?.ToList();
            return !valueFound.Any();
        }

        private async Task<User> GetUserAsync(Guid? userId)
        {
            if (!userId.HasValue) { return null; }

            var userCriteria = new UsersCriteria() { Id = userId };
            var userQuery = new GetUsersQuery(_context, new Request<UsersCriteria>(userCriteria));
            var userResult = await userQuery.ExecuteQueryAsync();
            return userResult.Data?.FirstOrDefault();
        }

        private async Task<ApprovalProcessor> GetNextApproverAsync(ApprovalHistory latestHistory)
        {
            var approvalProcessorRequest = new ApprovalProcessorRequest()
            {
                ApprovalHistory = latestHistory,
                TargetForCreation = true
            };
            var approvalProcessorQuery = new GetApprovalProcessorQuery(_context, approvalProcessorRequest);
            var approvalProcessorResult = await approvalProcessorQuery.ExecuteQueryAsync();
            return approvalProcessorResult.Data?.FirstOrDefault();
        }

        private async Task<ApprovalStatus> GetNextApprovalStatusAsync(
            ApprovalActionRequestDto request,
            Guid requesterUserId,
            IEnumerable<ApprovalHistory> latestBatchHistories)
        {
            var approvalPathCriteria = new UserModuleApprovalPathsCriteria();
            approvalPathCriteria.UserId = requesterUserId;
            approvalPathCriteria.EntityType = request.EntityType;

            var approvalPathQuery = new GetUserModuleApprovalPathsQuery(_context,
                new Request<UserModuleApprovalPathsCriteria>(approvalPathCriteria));
            var approvalPaths = await approvalPathQuery.ExecuteQueryAsync();
            var approvalPath = approvalPaths.Data.FirstOrDefault();
            if (approvalPath == null)
            {
                // The status of the entity is auto approved once there are no
                // assigned approval path to them.
                return ApprovalStatus.Approved;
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

            if (request.Action == ApprovalAction.Approve && executorUserId.HasValue)
            {
                // Validate if user is a approver when action is Approve
                var approverRequest = new ApproversCriteria() { UserId = executorUserId };
                var approverQuery = new GetApproversQuery(_context, new Request<ApproversCriteria>(approverRequest));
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

            // Validate approval action since this action can execute multiple times
            if (request.Action == ApprovalAction.Draft ||
                request.Action == ApprovalAction.Approve)
            {
                return (true, string.Empty);
            }

            return request.Action != latestHistory.ActionStatus ?
                (true, string.Empty) :
                (false, Resource.GetString(CoreResource.InvalidApprovalRequestActionOnState, request.Action.ToString()));
        }
    }
}
