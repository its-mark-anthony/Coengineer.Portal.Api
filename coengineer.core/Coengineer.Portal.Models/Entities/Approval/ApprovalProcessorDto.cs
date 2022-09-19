using System;

namespace Coengineer.Portal.Models
{
    public class ApprovalProcessorDto
    {
        public Guid? PreviousApproverId { get; set; }

        public string PreviousApprover { get; set; }

        public Guid? NextApproverId { get; set; }

        public string NextApprover { get; set; }

        public bool? IsPendingOnOthers { get; set; }

        public bool? IsUnderMyApproval { get; set; }

        public bool? IsUserView { get; set; }
    }
}
