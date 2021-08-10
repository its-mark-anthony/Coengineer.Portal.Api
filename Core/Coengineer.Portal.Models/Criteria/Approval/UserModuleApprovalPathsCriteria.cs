using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class UserModuleApprovalPathsCriteria : UserModuleApprovalPathsCriteriaDto
    {
        public Guid? UserId { get; set; }

        public Guid? ModuleId { get; set; }

        public ModuleCode? EntityType { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> ApprovalPathIds { get; set; }
    }
}
