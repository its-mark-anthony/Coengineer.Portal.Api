using System;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class TimeoffApprovalHistory : DbEntityBase
    {
        public Guid? ApproverId { get; set; }

        public Guid TimeoffId { get; set; }

        public int Status { get; set; }

        public LocalDateTime ApprovedOn { get; set; }

        public string Comment { get; set; }
    }
}
