using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimesheetStatusDetailsUpdateDto
    {
        public Guid UserId { get; set; }

        public ApprovalStatus ApprovalStatus { get; set; }

        public Guid ApproverId { get; set; }

        public TimesheetStatusUpdateDto StatusUpdate { get; set; }
    }
}
