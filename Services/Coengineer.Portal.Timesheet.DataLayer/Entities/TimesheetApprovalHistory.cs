using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetApprovalHistory : DbEntityBase
    {
        public Guid? ApproverId { get; set; }

        public Guid TimesheetId { get; set; }

        public ApprovalStatus Status { get; set; }

        public Instant ApprovedOn { get; set; }

        public string Comment { get; set; }
    }
}
