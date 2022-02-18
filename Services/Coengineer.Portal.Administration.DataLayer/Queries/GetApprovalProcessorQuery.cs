using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetApprovalProcessorQuery : DbQueryBase<ApprovalProcessor>
    {
        private readonly AdministrationDbContext _context;
        private readonly ApprovalProcessorRequest _request;

        public GetApprovalProcessorQuery(
            AdministrationDbContext context,
            ApprovalProcessorRequest request)
            : base(context.UserContext)
        {
            _context = context;
            _request = request;
        }

        protected async override Task<IQueryable<ApprovalProcessor>> PerformQueryAsync()
        {
            var approvalProcessor = new ApprovalProcessor();

            // Set the previous approver details
            var previousApprover = _request.ApprovalHistory?.Approver;
            if (previousApprover != null)
            {
                approvalProcessor.PreviousApproverId = previousApprover.Id;
                approvalProcessor.PreviousApprover = previousApprover.GenerateDisplayName();
            }

            // Set the next approver details based on existing record of approver in history
            if (_request.ApprovalHistory.NextApproverId.HasValue)
            {
                approvalProcessor.NextApproverId = _request.ApprovalHistory.NextApproverId;
                approvalProcessor.NextApprover = _request.ApprovalHistory.NextApprover;
                approvalProcessor.isPendingOnOthers = _request.UserApproverId != approvalProcessor.NextApproverId;
                return new List<ApprovalProcessor>() { approvalProcessor }.AsQueryable();
            }

            var relatedApprovalPath = new ApprovalPath();
            if (_request.IsEntityModuleApprovalPath)
            {
                // Set next approver details based on approval paths of entity modules
                relatedApprovalPath = _context.EntityModuleApprovalPaths
                    .Include(entity => entity.Module)
                    .Include(entity => entity.ApprovalPath)
                        .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                            .ThenInclude(approvalPathItem => approvalPathItem.Approver)
                                .ThenInclude(approver => approver.User)
                    .Where(entity => entity.EntityId == _request.EntityParentId
                        && entity.Module.Code == _request.ApprovalHistory.ModuleCode)
                    .Select(entity => entity.ApprovalPath)
                    .FirstOrDefault();
            }
            else
            {
                // Set next approver details based on approval paths of users
                relatedApprovalPath = _context.UserModuleApprovalPaths
                    .Include(entity => entity.Module)
                    .Include(entity => entity.ApprovalPath)
                        .ThenInclude(approvalPath => approvalPath.ApprovalPathItems)
                            .ThenInclude(approvalPathItem => approvalPathItem.Approver)
                                .ThenInclude(approver => approver.User)
                    .Where(entity => entity.UserId == _request.ApprovalHistory.UserId
                        && entity.Module.Code == _request.ApprovalHistory.ModuleCode)
                    .Select(entity => entity.ApprovalPath)
                    .FirstOrDefault();
            }

            var approvalPathItems = relatedApprovalPath?.ApprovalPathItems
                .OrderBy(entity => entity.ApprovalOrderNumber)
                .ToList();

            // Validates related approval path based on the recent history information
            if (approvalPathItems.IsNullOrEmpty())
            {
                return new List<ApprovalProcessor>() { approvalProcessor }.AsQueryable();
            }

            // Filter only histories which was done by the approvers and not by user
            var relatedHistoryCount = await _context.ApprovalHistories
                .Where(entity => entity.EntityId == _request.ApprovalHistory.EntityId &&
                    entity.ModuleCode == _request.ApprovalHistory.ModuleCode &&
                    entity.BatchNumber == _request.ApprovalHistory.BatchNumber &&
                    entity.EntityStatus == ApprovalStatus.WaitingForApproval)
                .CountAsync();

            // Since related history count is the actual count of the one who dispatched the event.
            // Then we can consider it as next target index.
            //var nextApproverTargetIdx = Math.Max(_request.TargetForCreation ? relatedHistoryCount + 1 : relatedHistoryCount, 0);
            var nextApproverTargetIdx = Math.Max(relatedHistoryCount, 0);
            nextApproverTargetIdx = Math.Min(nextApproverTargetIdx, approvalPathItems.Count() - 1);

            var associatedItem = _request.ApprovalHistory.EntityStatus == ApprovalStatus.WaitingForApproval ?
                approvalPathItems[nextApproverTargetIdx] :
                null;

            if (_request.UserApproverId.HasValue)
            {
                approvalProcessor.IsUnderMyApproval = approvalPathItems.Exists(approvalPath =>
                    approvalPath.ApproverId == _request.UserApproverId);
            }

            if (associatedItem != null)
            {
                approvalProcessor.NextApproverId = associatedItem.Approver.Id;
                approvalProcessor.NextApprover = associatedItem.Approver.GenerateDisplayName();

                if (_request.UserApproverId.HasValue)
                {
                    approvalProcessor.isPendingOnOthers = associatedItem.Approver.Id != _request.UserApproverId;
                }
            }
            return new List<ApprovalProcessor>() { approvalProcessor }.AsQueryable();
        }
    }
}
