using System;

namespace Coengineer.Portal.Models
{
    public class UserModuleApprovalPathDto : EntityBaseDto
    {
        public Guid ApprovalPathId { get; set; }

        public Guid UserId { get; set; }

        public Guid ModuleId { get; set; }

        public ApprovalPathDto ApprovalPath { get; set; }

        public ModuleDto Module { get; set; }

        public UserDto User { get; set; }
    }
}
