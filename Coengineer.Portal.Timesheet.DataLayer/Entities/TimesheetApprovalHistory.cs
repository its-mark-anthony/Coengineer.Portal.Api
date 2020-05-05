using System;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetApprovalHistory : DbEntityBase
    {
        public Guid? ApproverId { get; set; }

        public Guid TimesheetId { get; set; }

        public int Status { get; set; }

        public LocalDateTime ApprovedOn { get; set; }

        public string Comment { get; set; }
    }
}
