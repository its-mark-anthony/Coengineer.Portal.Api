using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathsCriteria : ApprovalPathsCriteriaDto
    {
        public Guid? UserId { get; set; }

        public bool IncludeApprovalPathItems { get; set; }
    }
}
