using Coengineer.Portal.Shared;
using System;
using System.Linq;

namespace Coengineer.Portal.Models
{
    public class ApprovalQueueCriteria : ApprovalQueueCriteriaDto
    {
        public Guid? ApproverUserId { get; set; }

        public bool IsUnderEntityApprovalPath =>
            CommonUtility
                .GetEntityModuleApprovalPathTypes()
                .Contains(EntityType);
    }
}
