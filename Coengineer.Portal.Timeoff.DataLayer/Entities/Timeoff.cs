using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class Timeoff : DbEntityBase, IDbEntityAuthorizeUser
    {
        public Guid AuthorizeUserId { get; set; }

        public int Status { get; set; }

        public int Type { get; set; }

        public int Range { get; set; }

        public LocalDateTime DateFrom { get; set; }

        public LocalDateTime DateTo { get; set; }

        public string Comment { get; set; }

        public int ApprovalSequenceNumber { get; set; }

        public virtual IEnumerable<TimeoffApprovalHistory> TimeoffApprovalHistories { get; set; }
    }
}
