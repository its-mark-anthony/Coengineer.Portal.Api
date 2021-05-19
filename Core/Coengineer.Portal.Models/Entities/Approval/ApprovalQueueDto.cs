using System;

namespace Coengineer.Portal.Models
{
    public class ApprovalQueueDto
    {
        public string UserFullName { get; set; }

        public dynamic ResourceObject { get; set; }

        public Guid PreviousApproverId { get; set; }

        public ApproverDto PreviousApprover { get; set; }

        public Guid NextApproverId { get; set; }

        public ApproverDto NextApprover { get; set; }
    }
}
