using System;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class UserRoleDto : EntityBaseDto, IAuditableCreate
    {
        public UserDto User { get; set; }

        public RoleDto Role { get; set; }

        // Audit
        public Instant CreatedOn { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }
    }
}
