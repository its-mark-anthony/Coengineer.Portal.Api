using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalHistoriesCriteriaDto : EntityBaseCriteria
    {
        public Guid? EntityId { get; set; }

        public EntityType? TargetEntityType { get; set; }
    }
}