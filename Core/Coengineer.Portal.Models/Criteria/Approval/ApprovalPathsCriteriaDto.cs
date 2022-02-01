using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathsCriteriaDto : EntityBaseCriteria
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public EntityType? EntityType { get; set; }
    }
}
