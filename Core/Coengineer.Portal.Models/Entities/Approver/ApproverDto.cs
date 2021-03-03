using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApproverDto : EntityBaseDto, IAuditableCreate
    {
        public Guid UserId { get; set; }

        public UserDto User { get; set; }

        public string Name => User?.FullName;

        // Audit
        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
