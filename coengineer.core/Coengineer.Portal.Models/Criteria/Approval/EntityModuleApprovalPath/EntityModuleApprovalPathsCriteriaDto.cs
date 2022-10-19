using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class EntityModuleApprovalPathsCriteriaDto : BaseFilterCriteria
    {
        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public EntityType? TargetEntityType { get; set; }

        public IEnumerable<Guid> ApprovalPathIds { get; set; }
    }
}
