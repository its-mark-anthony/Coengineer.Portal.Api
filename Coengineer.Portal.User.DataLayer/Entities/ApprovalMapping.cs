using System;
using Coengineer.Portal.Core;
using NodaTime;

namespace Coengineer.Portal.User.DataLayer
{
    public class ApprovalMapping : DbEntityBase
    {
        public Guid ApproverId { get; set; }

        public Guid TimesheetId { get; set; }

        public LocalDateTime ApprovedOn { get; set; }

        public string Comment { get; set; }

        public virtual Approver Approver { get; set; }
    }
}
