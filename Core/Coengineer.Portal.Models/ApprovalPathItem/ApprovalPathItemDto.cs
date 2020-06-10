using System;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemDto : EntityBaseDto
    {
        public Guid ApprovalPathId { get; set; }

        public Guid ApproverId { get; set; }

        public int ApprovalOrderNumber { get; set; }

        public ApproverDto Approver { get; set; }
    }
}
