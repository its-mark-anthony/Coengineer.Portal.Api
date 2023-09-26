using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Timesheet : DbEntityBase, IEntityUserAuthorized, IDbTenant, IDbCompany
    {
        public Guid UserId { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public virtual ICollection<TimesheetDaily> TimesheetDailies { get; set; }

        public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; }

        public virtual ICollection<TimeoffRange> TimeoffRanges{ get; set; }


        [NotMapped]
        public ApprovalHistory LatestHistory => ApprovalHistories?
            .GroupBy(history => history.EntityId)
            .Select(group => group.Where(items => group.Max(groupMax => groupMax.BatchNumber) == items.BatchNumber)
                                          .OrderByDescending(item => item.CreatedOn)?
                                          .FirstOrDefault())
            .FirstOrDefault();

        [NotMapped]
        public ApprovalStatus Status => LatestHistory?.EntityStatus ?? ApprovalStatus.None;

        /* Multi-Tenancy */
        public Guid TenantId { get; set; }
        public Guid CompanyId { get; set; }
    }
}
