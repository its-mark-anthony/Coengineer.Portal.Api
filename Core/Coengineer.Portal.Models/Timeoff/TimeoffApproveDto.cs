using System;

namespace Coengineer.Portal.Models
{
    public class TimeoffApproveDto
    {
        public bool IsFinalApprover { get; set; }

        public int ApproverSequenceNumber { get; set; }

        public Guid ApproverId { get; set; }

        public TimeoffStatusUpdate StatusUpdate { get; set; }
    }
}
