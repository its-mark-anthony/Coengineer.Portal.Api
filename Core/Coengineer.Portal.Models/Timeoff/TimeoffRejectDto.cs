using System;

namespace Coengineer.Portal.Models
{
    public class TimeoffRejectDto
    {
        public int ApproverSequenceNumber { get; set; }

        public Guid ApproverId { get; set; }

        public TimeoffStatusUpdate StatusUpdate { get; set; }
    }
}
