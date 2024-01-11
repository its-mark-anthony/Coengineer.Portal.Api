using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ProcurementActionPermission : IApprovalActionPermission
    {
        public ICollection<ApprovalAction> GetApprovalActionPermissions()
        {
            return new List<ApprovalAction>()
            {
                ApprovalAction.None,
                ApprovalAction.Draft,
                ApprovalAction.Submit,
                ApprovalAction.Approve,
                ApprovalAction.Reopen,
                ApprovalAction.Reject,
                ApprovalAction.Cancel
            };
        }
    }
}
