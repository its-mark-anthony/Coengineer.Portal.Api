using System;

namespace Coengineer.Portal.Models
{
    public class ApprovalQueueCriteria : ApprovalQueueCriteriaDto
    {
        public Guid? ApproverUserId { get; set; }

        public Guid EntityParentId { get; set; }
    }
}
