using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ProjectApprovalPathSaveDto
    {
        public Guid ApprovalPathId { get; set; }

        // This would be for future improvement if we want
        // to consider separate approval path for procurement, invoicing, and other stuff.
        public EntityType TargetEntityType { get; set; }
    }
}
