using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalHistory : DbEntityBase
    {
        public Guid UserId { get; set; }

        public virtual User User { get; set; }

        public Guid? ApproverId { get; set; }

        public virtual Approver Approver { get; set; }

        public Guid EntityId { get; set; }

        public ApprovalStatus EntityStatus { get; set; }

        public ApprovalAction ActionStatus { get; set; }

        public Instant ApprovedOn { get; set; }

        public string Comment { get; set; }

        public ModuleCode ModuleCode { get; set; }

        public int BatchNumber { get; set; }
    }
}
