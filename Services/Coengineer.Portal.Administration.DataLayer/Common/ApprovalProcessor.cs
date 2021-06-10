using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    /// <summary>
    /// TODO(apascual): Add this once CE20025-367 is completed
    /// </summary>
    public class ApprovalProcessor
    {
        public Guid? PreviousApproverId { get; set; }

        public string PreviousApprover { get; set; }

        public Guid? NextApproverId { get; set; }

        public string NextApprover { get; set; }

        public bool isPendingOnOthers { get; set; }
    }
}
