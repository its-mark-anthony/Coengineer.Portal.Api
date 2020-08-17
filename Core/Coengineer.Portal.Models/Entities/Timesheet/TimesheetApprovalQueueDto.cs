using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimesheetApprovalQueueDto : TimesheetDto
    {
        public Guid UserId { get; set; }

        public string UserFullName { get; set; }

        public decimal TimeoffDuration { get; set; }

        public int ApprovalSequenceNumber { get; set; }

        public PendingApproverType PendingApprover { get; set; } = PendingApproverType.None;

        public decimal TotalWorkHours => Math.Max((TotalHours), 0);
    }
}
