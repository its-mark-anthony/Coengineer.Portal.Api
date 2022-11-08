using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class EntityModuleApprovalPathSaveDto
    {
        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public Guid ApprovalPathId { get; set; }

        public EntityType TargetEntityType { get; set; }
    }
}
