using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApprovalHistoryDto : EntityBaseDto
    {
        public Guid UserId { get; set; }

        public Guid? ApproverId { get; set; }

        public Guid EntityId { get; set; }

        // TODO(apascual): Check if we change to EntityType
        public ModuleCode ModuleCode { get; set; }

        // TODO(apascual): Do we still need this on approval status? since we need to declare the status dynamically
        public ApprovalStatus EntityStatus { get; set; }

        public ApprovalAction ActionStatus { get; set; }

        public Instant ApprovedOn { get; set; }

        public string Comment { get; set; }

        public string CreatedBy { get; set; }

        public int BatchNumber { get; set; }
    }
}
