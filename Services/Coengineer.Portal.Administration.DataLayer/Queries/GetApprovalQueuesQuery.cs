using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalQueuesQuery : DbQueryBase<ApprovalQueueItem, ApprovalQueueCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetApprovalQueuesQuery(
            AdministrationDbContext context,
            Request<ApprovalQueueCriteria> request)
            : base(request, RequestFilterBit.None)
        {
            _context = context;
        }

        protected async override Task<IQueryable<ApprovalQueueItem>> PerformQueryAsync()
        {
            // Gets all list of currently logged-in user approval paths
            var userApprovalPaths = _context.ApprovalPaths
                .Include(entity => entity.ApprovalPathItems)
                    .ThenInclude(approvalItem => approvalItem.Approver)
                .Where(entity => entity.ApprovalPathItems
                    .Any(approvalItem => approvalItem.Approver.UserId == Criteria.ApproverUserId))
                .AsEnumerable();

            // Gets all the users assigned to my approval path
            var usersAssigned = _context.UserModuleApprovalPaths
                .Where(entity => entity.Module.Code == Criteria.EntityType
                    && userApprovalPaths.Any(approvalPath => approvalPath.Id == entity.ApprovalPathId))
                .Include(entity => entity.User)
                .Select(entity => entity.User)
                .AsEnumerable();

            // Gets the associated approver for the logged in user
            var userApprover = userApprovalPaths
                .SelectMany(entity => entity.ApprovalPathItems.Select(approvalItem => approvalItem.Approver))
                .Where(approver => approver.UserId == Criteria.ApproverUserId)
                .FirstOrDefault();

            // Gets all Waiting for approvals list id and set the pagination for it
            // because we cannot call the groupBy clause here since it will be loaded all records in memory that takes forever.
            // However, the issue on this one is its fully dependent on CreatedOn, so once the
            // CreatedOn is incorrectly added in the database, the record will mess up
            var orderedHistories = _context.ApprovalHistories
                .Where(entity => entity.ModuleCode == Criteria.EntityType &&
                    usersAssigned.Any(user => user.Id == entity.UserId))
                .Include(entity => entity.User)
                .Include(entity => entity.Approver)
                .OrderByDescending(entity => entity.CreatedOn);

            var pendingHistories = orderedHistories
                .Where(source => !orderedHistories.Any(target =>
                    source.EntityId == target.EntityId &&
                    source.BatchNumber <= target.BatchNumber &&
                    source.CreatedOn < target.CreatedOn))

                .ConditionalWhere(() => Criteria.DateFrom.HasValue,
                    source => source.CreatedOn >= Criteria.DateFrom.Value)
                .ConditionalWhere(() => Criteria.DateTo.HasValue,
                    source => source.CreatedOn <= Criteria.DateTo.Value)
                .ConditionalWhere(() => !Criteria.Statuses.IsNullOrEmpty(),
                    source => Criteria.Statuses.Contains(source.EntityStatus))
                .ConditionalWhere(() => Criteria.Statuses.IsNullOrEmpty(),
                    source => source.EntityStatus == ApprovalStatus.WaitingForApproval)
                .ConditionalWhere(() => Criteria.Others,
                    source => source.NextApproverId != userApprover.Id)
                .ConditionalWhere(() => !Criteria.Others,
                    source => source.NextApproverId == userApprover.Id);

            // TODO(apascual): Compare this query result against the pendingApprovalsQuery on unit test
            //var testGroup = _context.ApprovalHistories
            //    .Where(entity => entity.ModuleCode == Criteria.EntityType &&
            //        usersAssigned.Any(user => user.Id == entity.UserId))
            //    .Include(entity => entity.User)
            //    .OrderByDescending(entity => entity.BatchNumber)
            //    .OrderByDescending(entity => entity.CreatedOn)
            //    .AsEnumerable()
            //    .GroupBy(entity => entity.EntityId)
            //    .Select(group => group.OrderByDescending(item => item.BatchNumber).FirstOrDefault())
            //    .Where(source => source.EntityStatus == ApprovalStatus.WaitingForApproval)
            //    .ToList();

            TotalCount = pendingHistories.Count();
            pendingHistories = pendingHistories.ApplyPaging(Criteria?.Paging);
            if (pendingHistories.IsNullOrEmpty())
            {
                return new List<ApprovalQueueItem>().AsQueryable();
            }

            var approvalQueueList = new List<ApprovalQueueItem>();
            var pendingsHistoryList = await pendingHistories.ToListAsync();
            pendingsHistoryList.ForEach(history =>
            {
                var nextApproverName = string.Empty;
                Guid? nextApproverId = null;

                if (history.NextApproverId.HasValue)
                {
                    nextApproverName = history.NextApprover;
                    nextApproverId = history.NextApproverId;
                }
                else
                {
                    // TODO(apascual): This soon will be deprecated
                    // since the next approver should be judge when dispatching data
                    var nextApprover = new GetApprovalQueueApproverQuery(
                        _context, MovementType.Forward, history)
                        .ExecuteQueryAsync()
                        .Result.Data.FirstOrDefault();
                    nextApproverName = nextApprover?.GenerateDisplayName();
                    nextApproverId = nextApprover?.Id;
                }

                // Skip record when obtaining others and next approver is me, also
                // skip when request is mine but the approver is others.
                var skipRecord = Criteria.Others && nextApproverId == Criteria.ApproverUserId ||
                    !Criteria.Others && nextApproverId != Criteria.ApproverUserId;
                if (skipRecord)
                {
                    TotalCount -= 1;
                    return;
                }

                var previousApprover = history?.Approver;
                var approvalQueueItem = new ApprovalQueueItem()
                {
                    UserFullName = history?.User?.GenerateDisplayName(),
                    EntityId = history.EntityId,
                    EntityType = history.ModuleCode,
                    ApprovalStatus = history.EntityStatus,
                    ApprovalProcessor = new ApprovalProcessor()
                    {
                        NextApprover = nextApproverName,
                        NextApproverId = nextApproverId,
                        PreviousApprover = previousApprover == null ? null : previousApprover?.GenerateDisplayName(),
                        PreviousApproverId = previousApprover?.Id,
                        isPendingOnOthers = userApprover?.Id != nextApproverId
                    }
                };
                approvalQueueList.Add(approvalQueueItem);
            });
            return approvalQueueList.AsQueryable();
        }
    }
}
