using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalHistory : DbEntityBase
    {
        public Guid? ApproverId { get; set; }

        public Guid EntityId { get; set; }

        public ApprovalStatus Status { get; set; }

        public Instant ApprovedOn { get; set; }

        public string Comment { get; set; }

        public ModuleCode ModuleCode { get; set; }
    }
}
