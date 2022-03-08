using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public interface IApprovalActionPermission
    {
        ICollection<ApprovalAction> GetApprovalActionPermissions();
    }
}
