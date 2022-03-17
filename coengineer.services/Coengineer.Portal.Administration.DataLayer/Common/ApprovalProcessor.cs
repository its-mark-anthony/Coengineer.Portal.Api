using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalProcessor
    {
        public Guid? PreviousApproverId { get; set; }

        public string PreviousApprover { get; set; }

        public Guid? NextApproverId { get; set; }

        public string NextApprover { get; set; }

        public bool? isPendingOnOthers { get; set; }

        public bool IsUnderMyApproval { get; set; }
    }
}
