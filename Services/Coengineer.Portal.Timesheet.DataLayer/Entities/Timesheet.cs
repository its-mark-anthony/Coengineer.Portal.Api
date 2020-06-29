using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class Timesheet : DbEntityBase, IDbEntityAuthorizeUser
    {
        public Guid ReferenceId { get; set; }

        public Guid UserId { get; set; }

        public ApprovalStatus Status { get; set; }

        public int ApprovalSequenceNumber { get; set; }

        public Instant DateFrom { get;set; }

        public Instant DateTo { get; set; }

        public virtual IEnumerable<TimesheetDaily> TimesheetDailies { get; set; }

        public virtual IEnumerable<TimesheetApprovalHistory> TimesheetApprovalHistories { get; set; }
    }
}
