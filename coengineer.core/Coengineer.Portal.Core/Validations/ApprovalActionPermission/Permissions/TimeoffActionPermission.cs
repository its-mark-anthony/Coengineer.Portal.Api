using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class TimeoffActionPermission : IApprovalActionPermission
    {
        public ICollection<ApprovalAction> GetApprovalActionPermissions()
        {
            return Enum.GetValues(typeof(ApprovalAction))
                .Cast<ApprovalAction>()
                .ToList();
        }
    }
}
