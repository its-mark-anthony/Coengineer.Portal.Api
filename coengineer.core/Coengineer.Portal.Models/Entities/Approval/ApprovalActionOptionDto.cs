using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApprovalActionOptionDto
    {
        public Instant CreatedOn { get; set; }

        public Guid ExecutorUserId { get; set; }
    }
}
