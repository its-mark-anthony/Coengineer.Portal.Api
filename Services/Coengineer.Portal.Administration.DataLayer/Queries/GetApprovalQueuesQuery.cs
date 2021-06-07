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
            : base(request)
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

            // Gets all Waiting for approvals list
            var latestApprovalHistories = _context.ApprovalHistories
                .Where(entity => entity.ModuleCode == Criteria.EntityType
                    && usersAssigned.Any(user => user.Id == entity.UserId))
                .Include(entity => entity.User)
                .OrderByDescending(entity => entity.BatchNumber)
                .OrderByDescending(entity => entity.CreatedOn)
                .AsEnumerable()
                .GroupBy(entity => entity.EntityId)
                .Select(group => group.FirstOrDefault())
                .Where(entity => entity.EntityStatus == ApprovalStatus.WaitingForApproval);

            if (latestApprovalHistories.IsNullOrEmpty())
            {
                return new List<ApprovalQueueItem>().AsQueryable();
            }

            // Gets corresponding approver pending information
            var approvalQueueList = new List<ApprovalQueueItem>();
            latestApprovalHistories.ToList().ForEach(history =>
            {
                var previousApprover = new GetApprovalQueueApproverQuery(
                    _context, MovementType.Backward, history)
                    .ExecuteQueryAsync()
                    .Result.Data.FirstOrDefault();

                var nextApprover = new GetApprovalQueueApproverQuery(
                    _context, MovementType.Forward, history)
                    .ExecuteQueryAsync()
                    .Result.Data.FirstOrDefault();

                // Skip record when obtaining others and next approver is me, also
                // skip when request is mine but the approver is others.
                var skipRecord = Criteria.Others && nextApprover.UserId == Criteria.ApproverUserId || 
                    !Criteria.Others && nextApprover?.UserId != Criteria.ApproverUserId;
                if (skipRecord)
                {
                    return;
                }

                var approvalQueueItem = new ApprovalQueueItem()
                {
                    UserFullName = $"{history?.User?.FirstName} {history?.User?.LastName}",
                    EntityId = history.EntityId,
                    EntityType = history.ModuleCode,
                    ApprovalStatus = history.EntityStatus,
                    NextApprover = nextApprover == null ? null : $"{nextApprover?.User?.FirstName} {nextApprover?.User?.LastName}",
                    NextApproverId = nextApprover?.Id,
                    PreviousApprover = previousApprover == null ? null : $"{previousApprover?.User?.FirstName} {previousApprover?.User?.LastName}",
                    PreviousApproverId = previousApprover?.Id,
                    isPendingOnOthers = Criteria.ApproverUserId != nextApprover?.UserId
                };
                approvalQueueList.Add(approvalQueueItem);
            });
            return await Task.Run(() => approvalQueueList.AsQueryable());
        }
    }
}
