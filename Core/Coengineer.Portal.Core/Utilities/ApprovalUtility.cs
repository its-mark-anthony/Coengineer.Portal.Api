using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ApprovalUtility
    {
        public static ApproverDto GetNextApprover(
            int sequenceNumber,
            Guid userId,
            IEnumerable<ApprovalPathSummaryDto> pathSummaries)
        {
            var pathSummary = pathSummaries.FirstOrDefault(pathSummary => pathSummary.UserIds.Contains(userId));
            if (pathSummary != null)
            {
                var pathItem = pathSummary.ApprovalPaths
                    .FirstOrDefault(pathItem => pathItem.ApprovalOrderNumber == sequenceNumber);
                if (pathItem != null)
                    return pathItem.Approver;
            }

            return null;
        }

        public static ApproverDto GetLastProcessor<HistoryDto>(
            IEnumerable<HistoryDto> histories,
            Guid userId,
            IEnumerable<ApprovalPathSummaryDto> pathSummaries)
                where HistoryDto : class, IHistoryDto
        {
            histories = histories.OrderBy(history => history.ApprovedOn);

            var approverStatuses = new[] { ApprovalStatus.Approved, ApprovalStatus.Rejected };
            var lastApprover = histories.LastOrDefault(history => approverStatuses.Contains(history.Status));
            if (lastApprover == null)
                return null;

            var pathSummary = pathSummaries.FirstOrDefault(pathSummary => pathSummary.UserIds.Contains(userId));
            if (pathSummary != null)
            {
                var pathItem = pathSummary.ApprovalPaths
                    .FirstOrDefault(pathItem => pathItem.ApproverId == lastApprover.ApproverId);
                if (pathItem != null)
                    return pathItem.Approver;
            }

            return null;
        }
    }
}
