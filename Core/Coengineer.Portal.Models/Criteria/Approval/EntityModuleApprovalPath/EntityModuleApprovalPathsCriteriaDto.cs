using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class EntityModuleApprovalPathsCriteriaDto : EntityBaseCriteria
    {
        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public Guid? ModuleId { get; set; }

        public EntityType? ModuleType { get; set; }
    }
}
