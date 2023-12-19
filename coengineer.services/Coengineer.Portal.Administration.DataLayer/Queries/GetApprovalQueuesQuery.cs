using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalQueuesQuery : DbQueryBase<ApprovalQueueItem, ApprovalQueueCriteria>
    {
        private readonly AdministrationDbContext _context;
        private readonly IApprovalApproversStatusQuery approvalApproversStatusQuery;

        public GetApprovalQueuesQuery(
            AdministrationDbContext context,
            Request<ApprovalQueueCriteria> request,
            IApprovalApproversStatusQuery approvalApproversStatusQuery)
            : base(context.UserContext, request, RequestFilterBit.None)
        {
            _context = context;
            this.approvalApproversStatusQuery = approvalApproversStatusQuery;
        }

        protected async override Task<IQueryable<ApprovalQueueItem>> PerformQueryAsync()
        {
            var pendingHistoryRequest = new Request<ApprovalQueueCriteria>(Request.Criteria);
            var pendingHistoriesQuery = new GetApprovalPendingHistoriesQuery(
                _context, pendingHistoryRequest);
            var pendingHistoriesResponse = await pendingHistoriesQuery.ExecuteQueryAsync();
            var pendingHistories = pendingHistoriesResponse?.Data?.ToList();
            if (pendingHistories.IsNullOrEmpty())
            {
                return new List<ApprovalQueueItem>().AsQueryable();
            }

            TotalCount = pendingHistoriesResponse.TotalCount;
            var userApprovalPaths = _context.ApprovalPaths
                .AsNoTracking()
                .Include(entity => entity.ApprovalPathItems)
                    .ThenInclude(approvalItem => approvalItem.Approver)
                .Where(entity => entity.ApprovalPathItems
                    .Any(approvalItem => approvalItem.Approver.UserId == Criteria.ApproverUserId))
                .AsEnumerable();

            var userApprover = userApprovalPaths
                .SelectMany(entity => entity.ApprovalPathItems.Select(approvalItem => approvalItem.Approver))
                .Where(approver => approver.UserId == Criteria.ApproverUserId)
                .FirstOrDefault();

            // Limit query per Id and Module Code
            var moduleTypes = pendingHistories
                .Select(history => history.TargetEntityType);
            var entityIds = pendingHistories
                .Select(history => history.EntityReferenceId ?? history.UserId);

            // Get Associated Approval Paths
            var modulePaths = _context.EntityModuleApprovalPaths
                .AsNoTracking()
                .Where(path => moduleTypes.Contains(path.TargetEntityType) && entityIds.Contains(path.EntityId))
                .AsEnumerable()
                .Select(path => new Tuple<Guid, EntityType>(path.EntityId, path.TargetEntityType))
                .Union(
                    _context.EntityModuleApprovalPaths
                    .AsNoTracking()
                    .Where(path => moduleTypes.Contains(path.TargetEntityType) && entityIds.Contains(path.EntityId))
                    .AsEnumerable()
                .Select(path => new Tuple<Guid, EntityType>(path.EntityId, path.TargetEntityType)))
                .Distinct();

            var approvalQueueList = new List<ApprovalQueueItem>();
            pendingHistories.ForEach(history =>
            {
                // Get the associated approval processor
                var approvalProcessorRequest = new ApprovalProcessorRequest()
                {
                    ApprovalHistory = history,
                    UserApproverId = userApprover?.Id,
                    EntityReferenceId = Request.Criteria.EntityReferenceId ?? history.EntityReferenceId ?? System.Guid.Empty,
                };
                var approvalProcessorQuery = new GetApprovalProcessorQuery(
                    _context, approvalProcessorRequest);
                var approvalProcessorResult = approvalProcessorQuery.ExecuteQueryAsync().Result;
                var approvalProcessor = approvalProcessorResult.Data?.FirstOrDefault();
                if (approvalProcessor == null) { return; }

                // Skip record when obtaining others and next approver is me, also
                // skip when request is mine but the approver is others.
                var skipRecord = !Criteria.Others && approvalProcessor.NextApproverId != userApprover.Id;
                if (skipRecord)
                {
                    TotalCount -= 1;
                    return;
                }

                var approvalApproversStatuses = approvalApproversStatusQuery.GetQuery(new ApprovalApproversStatusQueryFilter
                {
                    ApprovalHistoryId = history.Id,
                    TargetEntityType = history.TargetEntityType

                }).ToList();

                var approvalQueueItem = new ApprovalQueueItem()
                {
                    UserFullName = history?.User?.GenerateDisplayName(),
                    EntityId = history.EntityId,
                    EntityType = history.TargetEntityType,
                    ApprovalStatus = history.EntityStatus,
                    SubStatus = approvalProcessor.NextApproverSubStatus,

                    ApprovalProcessor = new ApprovalProcessorDto
                    {
                        IsPendingOnOthers = approvalProcessor.IsPendingOnOthers,
                        IsUnderMyApproval = approvalProcessor.IsUnderMyApproval,
                        IsUserView = history.UserId == UserContext.UserId,
                        PreviousApproverId = approvalProcessor.PreviousApproverId,
                        PreviousApprover = approvalProcessor.PreviousApprover,
                        NextApprover = approvalProcessor.NextApprover,
                        NextApproverId = approvalProcessor.NextApproverId
                    },
                    ApproverSubStatuses = approvalApproversStatuses,
                    HasApprovalPath = modulePaths.Any(
                        path => history.TargetEntityType == path.Item2 &&
                        (history.EntityReferenceId.HasValue && path.Item1 == history.EntityReferenceId.Value) ||
                        (history.UserId == path.Item1))
                };
                approvalQueueList.Add(approvalQueueItem);
            });
            return approvalQueueList.AsQueryable();
        }
    }
}
