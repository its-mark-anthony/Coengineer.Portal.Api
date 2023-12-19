using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemDto : EntityBaseDto, IAuditableCreate, IActivable
    {
        public Guid ApprovalPathId { get; set; }

        public Guid ApproverId { get; set; }

        public int ApprovalOrderNumber { get; set; }

        public ApproverDto Approver { get; set; }

        public bool IsActive { get; set; }

        public IEnumerable<string> SubStatuses { get; set; }

        // Audit
        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
