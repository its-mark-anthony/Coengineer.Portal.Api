using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class EntityModuleApprovalPathsCriteria : EntityModuleApprovalPathsCriteriaDto
    {
        public IEnumerable<Guid> ApprovalPathIds { get; set; }
    }
}
