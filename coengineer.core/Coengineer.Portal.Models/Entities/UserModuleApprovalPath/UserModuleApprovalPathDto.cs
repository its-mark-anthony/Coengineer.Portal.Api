using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class UserModuleApprovalPathDto : EntityBaseDto, IAuditableCreate
    {
        public ApprovalPathDetailsDto ApprovalPath { get; set; }

        public ModuleDto Module { get; set; }

        public UserDto User { get; set; }

        // Audit
        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
