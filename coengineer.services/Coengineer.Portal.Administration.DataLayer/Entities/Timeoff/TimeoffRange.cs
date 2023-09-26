using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class TimeoffRange : DbEntityBase, IEntityUserAuthorized, IDbTenant, IDbCompany
    {
        public Guid UserId { get; set; }

        public Instant StartDate { get; set; }

        public Instant EndDate { get; set; }

        public string Reference { get; set; }

        public bool IncludeWeekend { get; set; }

        public virtual ICollection<Timeoff> Timeoffs { get; set; }

        public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; }

        public virtual User User { get; set; }

        [NotMapped]
        public ApprovalHistory LatestHistory => ApprovalHistories?
            .GroupBy(history => history.EntityId)
            .Select(group => group.Where(items => group.Max(groupMax => groupMax.BatchNumber) == items.BatchNumber)
                .OrderByDescending(item => item.CreatedOn)?.FirstOrDefault())
            .FirstOrDefault();

        [NotMapped]
        public ApprovalStatus ApprovalStatus => LatestHistory?.EntityStatus ?? ApprovalStatus.None;

        [NotMapped]
        public bool CanUpdate =>
            ApprovalStatus == ApprovalStatus.None ||
            ApprovalStatus == ApprovalStatus.Drafted ||
            ApprovalStatus == ApprovalStatus.Reopened;

        [NotMapped]
        public virtual ICollection<Attachment> Attachments { get; set; }

         /* Multi-Tenancy */
        public Guid TenantId { get; set; }
        public Guid CompanyId { get; set; }
    }
}
