using System;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemsCriteria : ApprovalPathItemsCriteriaDto
    {
        public Guid? ApprovalPathId { get; set; }

        public Guid? ApproverId { get; set; }

        public Guid? UserId { get; set; }

        public bool SortByOrderNo { get; set; }
    }
}
