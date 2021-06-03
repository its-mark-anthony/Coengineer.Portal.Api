using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApprovalHistoryCreateDto
    {
        public Guid? ApproverId { get; set; }   // TODO(apascual): We don't need this as well isnt?

        public Guid EntityId { get; set; }

        public ApprovalStatus EntityStatus { get; set; }    // TODO(apascual): We dont need this isnt?

        public ApprovalAction ActionStatus { get; set; }

        public Instant ApprovedOn { get; set; } // TODO(apascual): We also dont need this

        public string Comment { get; set; }

        public ModuleCode ModuleCode { get; set; }

        public Guid UserId { get; set; }
    }
}
