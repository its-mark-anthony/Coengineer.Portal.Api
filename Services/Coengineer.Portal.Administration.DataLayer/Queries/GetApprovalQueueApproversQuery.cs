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
        private readonly ApprovalHistory _history;

        public GetApprovalQueueApproverQuery(
            AdministrationDbContext context,
            MovementType movementType,
            ApprovalHistory history)
        {
            _context = context;
            _movementType = movementType;
            _history = history;
        }

        protected async override Task<IQueryable<Approver>> PerformQueryAsync()
        {
            // TODO(apascual): Add Caching mechanism here for getting the list of approval path and histories
            ApprovalPathItem associatedItem;

            // Gets the related histories from recent history
            var relatedHistories = _context.ApprovalHistories
                .Where(entity => entity.EntityId == _history.EntityId
                    && entity.ModuleCode == _history.ModuleCode
                    && entity.BatchNumber == _history.BatchNumber);

            // Gets latest history
            var latestHistory = relatedHistories
                .OrderByDescending(entity => entity.BatchNumber)
                .OrderByDescending(entity => entity.CreatedOn)
                .FirstOrDefault();

            // Gets the related approval path based on the recent history information
            var relatedApprovalPath = _context.UserModuleApprovalPaths
                .Include(entity => entity.Module)
                .Include(entity => entity.ApprovalPath)
                    .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                        .ThenInclude(approvalPathItem => approvalPathItem.Approver)
                            .ThenInclude(approver => approver.User)
                .Where(entity => entity.UserId == _history.UserId
                    && entity.Module.Code == _history.ModuleCode)
                .FirstOrDefault()?.ApprovalPath;

            var approvalPathItems = relatedApprovalPath?.ApprovalPathItems
                .OrderBy(entity => entity.ApprovalOrderNumber)
                .ToList();

            if (approvalPathItems.IsNullOrEmpty())
            {
                return new List<Approver>().AsQueryable();
            }

            // Filter only histories which was done by the approvers and not by user
            var filteredHistories = relatedHistories.ToList()
                .FindAll(history => approvalPathItems.Any(approvalItem => approvalItem.ApproverId == history.ApproverId));

            if (_movementType == MovementType.Backward)
            {
                associatedItem = filteredHistories.Count() > 1 ?
                                approvalPathItems[Math.Max(filteredHistories.Count() - 2, 0)] :
                                null;
            }
            else
            {
                associatedItem = latestHistory?.EntityStatus == ApprovalStatus.WaitingForApproval ?
                    approvalPathItems[Math.Max(filteredHistories.Count() - 1, 0)] :
                    null;
            }
            return await Task.Run(() => new List<Approver>() { associatedItem?.Approver }.AsQueryable());
        }
    }
}
