using System;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemsCriteria : EntityBaseCriteria
    {
        public Guid? ApprovalPathId { get; set; }

        public Guid? ApproverId { get; set; }

        public bool IncludeApprover { get; set; }

        public bool IncludeUser { get; set; }

        public bool SortByOrderNo { get; set; }
    }
}
