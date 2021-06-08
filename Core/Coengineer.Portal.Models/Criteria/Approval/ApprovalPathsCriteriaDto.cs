using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathsCriteriaDto : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public ModuleCode? EntityType { get; set; }
    }
}
