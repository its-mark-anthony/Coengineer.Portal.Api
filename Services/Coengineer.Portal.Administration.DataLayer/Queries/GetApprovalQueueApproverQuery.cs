using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalQueueApproverQuery : DbQueryBase<Approver>
    {
        private readonly AdministrationDbContext _context;
        private readonly MovementType _movementType;
        private readonly ApprovalHistory _latestHistory;

        public GetApprovalQueueApproverQuery(
            AdministrationDbContext context,
            MovementType movementType,
            ApprovalHistory latestHistory)
        {
            _context = context;
            _movementType = movementType;
            _latestHistory = latestHistory;
        }

        protected async override Task<IQueryable<Approver>> PerformQueryAsync()
        {
            if (_movementType == MovementType.Backward)
            {
                return new List<Approver>() { _latestHistory?.Approver }.AsQueryable();
            }

            // TODO(apascual): Add Caching mechanism here for getting the list of approval path and histories
            ApprovalPathItem associatedItem;

            // Gets the related approval path based on the recent history information
            var relatedApprovalPath = _context.UserModuleApprovalPaths
                .Include(entity => entity.Module)
                .Include(entity => entity.ApprovalPath)
                    .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                        .ThenInclude(approvalPathItem => approvalPathItem.Approver)
                            .ThenInclude(approver => approver.User)
                .Where(entity => entity.UserId == _latestHistory.UserId
                    && entity.Module.Code == _latestHistory.ModuleCode)
                .Select(entity => entity.ApprovalPath)
                .FirstOrDefault();

            var approvalPathItems = relatedApprovalPath?.ApprovalPathItems
                .OrderBy(entity => entity.ApprovalOrderNumber)
                .ToList();

            if (approvalPathItems.IsNullOrEmpty())
            {
                return new List<Approver>().AsQueryable();
            }

            // Filter only histories which was done by the approvers and not by user
            var relatedHistoryCount = await _context.ApprovalHistories
                .Where(entity => entity.EntityId == _latestHistory.EntityId &&
                    entity.ModuleCode == _latestHistory.ModuleCode &&
                    entity.BatchNumber == _latestHistory.BatchNumber &&
                    entity.ActionStatus == ApprovalAction.Approve)
                .CountAsync();

            // Since related history count is the actual count of the one who dispatched the event.
            // Then we can consider it as next target index.
            var nextApproverTargetIdx = Math.Max(relatedHistoryCount, 0);
            nextApproverTargetIdx = Math.Min(nextApproverTargetIdx, approvalPathItems.Count() - 1);
            associatedItem = _latestHistory.EntityStatus == ApprovalStatus.WaitingForApproval ?
                approvalPathItems[nextApproverTargetIdx] :
                null;

            return new List<Approver>() { associatedItem?.Approver }.AsQueryable();
        }
    }
}
