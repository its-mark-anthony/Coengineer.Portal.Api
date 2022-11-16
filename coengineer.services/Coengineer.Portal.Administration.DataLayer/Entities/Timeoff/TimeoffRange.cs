using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class TimeoffRange : DbEntityBase, IEntityUserAuthorized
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
        public decimal DurationInHours
        {
            get
            {
                return Timeoffs?.Sum(timeoff => timeoff.DurationInHours) ?? 0M;
            }
        }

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
    }
}
