using System;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemCreateDto
    {
        public Guid ApproverId { get; set; }

        public int ApprovalOrderNumber { get; set; }
    }
}
