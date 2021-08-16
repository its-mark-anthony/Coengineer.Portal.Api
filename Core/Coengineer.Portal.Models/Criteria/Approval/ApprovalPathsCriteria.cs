using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathsCriteria : ApprovalPathsCriteriaDto
    {
        public Guid? UserId { get; set; }

        public bool IncludeApprovalPathItems { get; set; }

        public IEnumerable<Guid> Ids { get; set; }
    }
}
