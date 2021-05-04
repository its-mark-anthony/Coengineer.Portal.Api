using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimeoffApproveDto
    {
        public Guid UserId { get; set; }

        public Guid ApproverId { get; set; }

        public ApprovalStatus ApprovalStatus { get; set; }

        public TimeoffStatusUpdateDto StatusUpdate { get; set; }
    }
}
