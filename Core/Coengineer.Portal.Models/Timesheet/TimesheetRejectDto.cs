using System;

namespace Coengineer.Portal.Models
{
    public class TimesheetRejectDto
    {
        public int ApproverSequenceNumber { get; set; }

        public Guid ApproverId { get; set; }

        public TimesheetStatusUpdateDto StatusUpdate { get; set; }
    }
}
