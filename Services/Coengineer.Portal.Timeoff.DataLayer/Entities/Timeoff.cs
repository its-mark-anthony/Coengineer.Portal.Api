using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class Timeoff : DbEntityBase, IDbEntityAuthorizeUser
    {
        public Guid UserId { get; set; }

        public ApprovalStatus Status { get; set; }

        public TimeoffType Type { get; set; }

        public DayType Range { get; set; }

        public Instant DateFrom { get; set; }

        public Instant DateTo { get; set; }

        public string Comment { get; set; }

        public int ApprovalSequenceNumber { get; set; }

        public virtual IEnumerable<TimeoffApprovalHistory> TimeoffApprovalHistories { get; set; }
    }
}
