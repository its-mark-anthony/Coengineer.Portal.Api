using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemDto : EntityBaseDto, IAuditableCreate
    {
        public Guid ApprovalPathId { get; set; }

        public Guid ApproverId { get; set; }

        public int ApprovalOrderNumber { get; set; }

        public ApproverDto Approver { get; set; }

        public ActivationStatus Status { get; set; }

        // Audit
        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
