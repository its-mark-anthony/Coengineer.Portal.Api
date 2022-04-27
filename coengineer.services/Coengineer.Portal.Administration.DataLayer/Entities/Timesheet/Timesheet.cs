using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Timesheet : DbEntityBase, IEntityUserAuthorized
    {
        public Guid UserId { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public virtual ICollection<TimesheetDaily> TimesheetDailies { get; set; }

        [NotMapped]
        public ApprovalHistory LatestHistory => ApprovalHistories?
            .GroupBy(history => history.EntityId)
            .Select(group => group.Where(items => group.Max(groupMax => groupMax.BatchNumber) == items.BatchNumber)
                                          .OrderByDescending(item => item.CreatedOn)?
                                          .FirstOrDefault())
            .FirstOrDefault();

        [NotMapped]
        public ApprovalStatus Status => LatestHistory?.EntityStatus ?? ApprovalStatus.None;

        [NotMapped]
        public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; }
    }
}
