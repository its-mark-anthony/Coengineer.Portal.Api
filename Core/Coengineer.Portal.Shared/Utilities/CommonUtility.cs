using System.Collections.Generic;

namespace Coengineer.Portal.Shared
{
    public class CommonUtility
    {
        public static IEnumerable<DataOperator> GetGroupRequiredOperators()
        {
            return new List<DataOperator>()
            {
                DataOperator.Sum,
                DataOperator.Average,
                DataOperator.Percentage,
                DataOperator.Minimum,
                DataOperator.Maximum
            };
        }

        public static IEnumerable<ApprovalStatus> GetUnsubmittedStatuses()
        {
            return new List<ApprovalStatus>()
            {
                ApprovalStatus.None,
                ApprovalStatus.NotSubmitted,
                ApprovalStatus.Reopened,
                ApprovalStatus.Cancelled
            };
        }
    }
}
