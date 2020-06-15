using System;

namespace Coengineer.Portal.Models
{
    public class TimesheetApproveDetailsDto
    {
        public bool IsFinalApprover { get; set; }

        public int ApproverSequenceNumber { get; set; }

        public Guid ApproverId { get; set; }

        public TimesheetApproveDto StatusUpdate { get; set; }
    }
}
