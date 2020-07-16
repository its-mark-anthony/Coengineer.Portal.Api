using System;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemSaveDto
    {
        public Guid Id { get; set; }

        public Guid ApprovalPathId { get; set; }

        public Guid ApproverId { get; set; }

        public int ApprovalOrderNumber { get; set; }
    }
}
