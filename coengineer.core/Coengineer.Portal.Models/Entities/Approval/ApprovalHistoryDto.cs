using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApprovalHistoryDto
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid? ApproverId { get; set; }

        public Guid? EntityReferenceId { get; set; }

        public Guid EntityId { get; set; }

        public ApprovalStatus EntityStatus { get; set; }

        public ApprovalAction ActionStatus { get; set; }

        public string Comment { get; set; }

        public EntityType TargetEntityType { get; set; }

        public int BatchNumber { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }

        public Instant CreatedOn { get; set; }

        public string NextApprover { get; set; }
    }
}
