using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class UserModuleApprovalPathDto : EntityBaseDto, IAuditableCreate
    {
        public ApprovalPathDetailsDto ApprovalPath { get; set; }

        public UserDto User { get; set; }

        public EntityType TargetEntityType { get; set; }

        // Audit
        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
