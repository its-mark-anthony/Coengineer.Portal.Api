using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class TimesheetUnsubmittedDto : TimesheetDto, IApprovalDto
    {
        public string UserFullName { get; set; }

        public decimal TimeoffDuration { get; set; }

        public decimal TotalWorkHours => Math.Max((TotalHours), 0);

        public PendingApproverType PendingApprover { get; set; }
    }
}
