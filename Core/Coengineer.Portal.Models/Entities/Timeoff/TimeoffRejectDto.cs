using System;

namespace Coengineer.Portal.Models
{
    public class TimeoffRejectDto
    {
        public Guid UserId { get; set; }

        public Guid ApproverId { get; set; }

        public TimeoffStatusUpdateDto StatusUpdate { get; set; }
    }
}
