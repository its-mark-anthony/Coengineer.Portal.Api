using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Core
{
    public class ApprovalUtility
    {
        public static string GetNextApproverName(
            int sequenceNumber,
            Guid userId,
            IEnumerable<ApprovalPathSummaryDto> pathSummaries)
        {
            var approverName = string.Empty;

            var pathSummary = pathSummaries.FirstOrDefault(pathSummary => pathSummary.UserIds.Contains(userId));
            if (pathSummary != null)
            {
                var pathItem = pathSummary.ApprovalPaths
                    .FirstOrDefault(pathItem => pathItem.ApprovalOrderNumber == sequenceNumber);
                if (pathItem != null)
                    approverName = $"{ pathItem.Approver.User.FirstName } { pathItem.Approver.User.LastName }";
            }

            return approverName;
        }
    }
}
