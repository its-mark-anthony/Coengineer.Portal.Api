using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class Timesheet : DbEntityBase, IDbEntityAuthorizeUser
    {
        public Guid UserId { get; set; }

        public ApprovalStatus Status { get; set; } = ApprovalStatus.NotSubmitted;

        public int ApprovalSequenceNumber { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        [NotMapped]
        public decimal TotalHours => (TimesheetDailies == null) ? 0m : TimesheetDailies.Sum(entity => entity.TotalHours);

        public virtual IEnumerable<TimesheetDaily> TimesheetDailies { get; set; }

        public virtual IEnumerable<TimesheetApprovalHistory> TimesheetApprovalHistories { get; set; }
    }
}
