using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectManagerDto : EntityBaseDto, IAuditableCreate
    {
        public Guid UserId { get; set; }

        public string UserFullName { get; set; }

        // Audit
        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
