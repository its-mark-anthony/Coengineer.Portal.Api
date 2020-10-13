using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimesheetApproveDto
    {
        public int ApproverSequenceNumber { get; set; }

        public ApproverType ApproverType { get; set; }

        public Guid ApproverId { get; set; }

        public TimesheetStatusUpdateDto StatusUpdate { get; set; }
    }
}
