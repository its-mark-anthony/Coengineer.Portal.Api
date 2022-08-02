using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class EntityModuleApprovalPathsCriteriaDto : EntityBaseCriteria
    {
        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public EntityType? ModuleCode { get; set; }
    }
}
