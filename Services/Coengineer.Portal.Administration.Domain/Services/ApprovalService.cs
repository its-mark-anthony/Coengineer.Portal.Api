using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public class ApprovalService : EntityServiceBase<AdministrationDbContext>, IApprovalService
    {
        private readonly IDictionary<ApprovalAction, ApprovalStatus> _approvalActionStateMap;

        public ApprovalService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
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
            var query = new GetApprovalHistoriesQuery2(DbContext, request);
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

        public async Task<Response<ApprovalStatusDto>> GetApprovalStatusAsync(ApprovalStatusRequestDto request)
        {
            // Gets all approval histories of request entity (if none return None status)
            var historyCriteria = new Request<ApprovalHistoriesCriteria>();
            historyCriteria.Criteria.EntityId = request.EntityId;
            historyCriteria.Criteria.ModuleCode = request.EntityType;

            var historyQuery = new GetApprovalHistoriesQuery2(DbContext, historyCriteria);
            var historyResult = await historyQuery.ExecuteQueryAsync();
            if (historyResult.Failed || historyResult.Data.IsNullOrEmpty())
            {
                return Response<ApprovalStatusDto>.Success(null);
            }

            // Gets recent approval history batchsequence number from entity
            var approvalHistories = historyResult.Data.ToList();
            var recentBatchNumber = approvalHistories.Max(item => item.BatchNumber);
            var recentHistories = approvalHistories.FindAll(item => item.BatchNumber == recentBatchNumber);
            if (recentHistories.IsNullOrEmpty())
            {
                return Response<ApprovalStatusDto>.Success(null);
            }

            // Gets the approval path of the user based on module code
            var pathCriteria = new Request<UserModuleApprovalPathsCriteria>();
            pathCriteria.Criteria.IncludeApprovalPath = true;
            pathCriteria.Criteria.IncludeApprovalPathItems = true;
            pathCriteria.Criteria.UserId = recentHistories.First().UserId;

            var pathQuery = new GetUserModuleApprovalPathsQuery(DbContext, pathCriteria);
            var pathResult = await pathQuery.ExecuteQueryAsync();
            if (pathResult.Failed || pathResult.Data.IsNullOrEmpty())
            {
                return Response<ApprovalStatusDto>.Success(null);
            }
            var approvalPath = pathResult.Data.FirstOrDefault();
            var approvalPathItems = approvalPath.ApprovalPath.ApprovalPathItems
                .Where(item => item.Status == ActivationStatus.Active)
                .OrderBy(item => item.ApprovalOrderNumber)
                .ToList();

            // Gets most recent history of the approval histories
            var recentHistoriesSorted = recentHistories.OrderBy(item => item.CreatedOn).ToList();
            var recentHistory = recentHistories.Find(history =>
                history.CreatedOn.Equals(recentHistoriesSorted.Last().CreatedOn));

            // Get Pending Approvers and entity state
            ApproverDto previousApprover = null;
            ApproverDto nextApprover = null;

            if (recentHistory.ActionStatus == ApprovalAction.Submit ||
                recentHistory.ActionStatus == ApprovalAction.Approve)
            {
                previousApprover = await GetPreviousApproverAsync(recentHistories, approvalPathItems);
                nextApprover = await GetNextApproverAsync(recentHistories, approvalPathItems);
            }

            // In case the approvals was not yet completed or the count was not the same
            // It means the approval status is still waiting for approval or declined.
            // If its approved, it means we can still move forward. so we force it to waiting for approval
            _approvalActionStateMap.TryGetValue(recentHistory.ActionStatus, out var approvalState);

            if (recentHistories.Count != approvalPathItems.Count() &&
                (recentHistory.ActionStatus == ApprovalAction.Submit ||
                recentHistory.ActionStatus == ApprovalAction.Approve))
            {
                approvalState = ApprovalStatus.WaitingForApproval;
            }

            var recentStatus = new ApprovalStatusDto()
            {
                EntityId = request.EntityId,
                EntityType = request.EntityType,
                Status = approvalState,
                NextApprover = nextApprover?.Name,
                NextApproverId = nextApprover?.Id,
                PreviousApprover = previousApprover?.Name,
                PreviousApproverId = previousApprover?.Id
            };
            return Response<ApprovalStatusDto>.Success(recentStatus);
        }

        public async Task<Response<List<ApprovalQueueDto>>> GetApprovalQueueAsync()
        {
            throw new System.NotImplementedException();
        }

        public async Task<Response<List<ApprovalQueueDto>>> GetOthersApprovalQueueAsync()
        {
            throw new System.NotImplementedException();
        }

        public async Task<Response<ApprovalHistoryDto>> DispatchApprovalActionAsync(ApprovalActionRequestDto request)
        {
            throw new System.NotImplementedException();
        }

        private async Task<ApproverDto> GetPreviousApproverAsync(
            List<ApprovalHistory> histories,
            List<ApprovalPathItem> approvalPathItems)
        {
            ApproverDto previousApprover = null;

            var previousApproval = histories.Count() > 1 ?
                            approvalPathItems[histories.Count() - 2] :
                            null;

            if (!Equals(previousApproval, null))
            {
                var approverRequest = new Request<ApproversCriteria>();
                approverRequest.Criteria.Id = previousApproval.ApproverId;

                var approverQuery = new GetApproversQuery(DbContext, approverRequest);
                var approverResult = await approverQuery.ExecuteQueryAsync();
                if (approverResult.Succeeded)
                {
                    previousApprover = Mapper.Map<ApproverDto>(approverResult.Data.First());
                }
            }
            return previousApprover;
        }

        private async Task<ApproverDto> GetNextApproverAsync(
            List<ApprovalHistory> histories,
            List<ApprovalPathItem> approvalPathItems)
        {
            ApproverDto nextApprover = null;

            var nextApproval = histories.Count == approvalPathItems.Count() ?
                null :
                approvalPathItems[histories.Count() - 1];

            if (!Equals(nextApproval, null))
            {
                var nextApproverRequest = new Request<ApproversCriteria>();
                nextApproverRequest.Criteria.Id = nextApproval.ApproverId;

                var nextApproverQuery = new GetApproversQuery(DbContext, nextApproverRequest);
                var nextApproverResult = await nextApproverQuery.ExecuteQueryAsync();
                if (nextApproverResult.Succeeded)
                {
                    nextApprover = Mapper.Map<ApproverDto>(nextApproverResult.Data.FirstOrDefault());
                }
            }
            return nextApprover;
        }
    }
}
