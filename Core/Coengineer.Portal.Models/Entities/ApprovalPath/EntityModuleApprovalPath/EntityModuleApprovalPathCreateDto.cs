using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class EntityModuleApprovalPathCreateDto
    {
        [PropertyRequired]
        public Guid EntityId { get; set; }

        [PropertyRequired]
        public EntityType EntityType { get; set; }

        [PropertyRequired]
        public Guid ApprovalPathId { get; set; }

        [PropertyRequired]
        public Guid ModuleId { get; set; }
    }
}
