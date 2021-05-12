using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimesheetApprovalQueueDto : TimesheetDto, IApprovalDto, IApprovable
    {
        public string UserFullName { get; set; }

        public decimal TimeoffDuration { get; set; }

        public PendingApproverType PendingApprover { get; set; } = PendingApproverType.None;

        public decimal TotalWorkHours => TotalHours + TimeoffDuration;

        public Guid? NextApproverUserId { get; set; }

        public string NextApprover { get; set; }

        public Guid? ProcessedByUserId { get; set; }

        public string ProcessedBy { get; set; }
    }
}
