using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimesheetOverdueDto : TimesheetDto, IApprovalDto, IApprovable
    {
        public string UserFullName { get; set; }

        public decimal TimeoffDuration { get; set; }

        public decimal TotalWorkHours => TotalHours + TimeoffDuration;

        public PendingApproverType PendingApprover { get; set; }

        public Guid? ProcessedById { get; set; }

        public string ProcessedBy { get; set; }

        public Guid? NextApproverId { get; set; }

        public string NextApprover { get; set; }
    }
}
