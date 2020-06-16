using System;

namespace Coengineer.Portal.Models
{
    public class TimesheetApproveDto
    {
        public bool IsFinalApprover { get; set; }

        public int ApproverSequenceNumber { get; set; }

        public Guid ApproverId { get; set; }

        public TimesheetStatusUpdateDto StatusUpdate { get; set; }
    }
}
