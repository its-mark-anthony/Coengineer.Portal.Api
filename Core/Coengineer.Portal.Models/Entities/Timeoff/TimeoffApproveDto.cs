using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimeoffApproveDto
    {
        public ApproverType ApproverType { get; set; }

        public int ApproverSequenceNumber { get; set; }

        public Guid ApproverId { get; set; }

        public TimeoffStatusUpdate StatusUpdate { get; set; }
    }
}
