using System;

using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApprovalActionOptionDto
    {
        public Instant CreatedOn { get; set; }

        public Guid ExecutorUserId { get; set; }

        // Note: This item is used for skipping approval process of the entity
        public bool? IsAutoApproved { get; set; }
    }
}
