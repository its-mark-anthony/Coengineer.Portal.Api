using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathsCriteria : EntityBaseCriteria
    {
        public Guid? UserId { get; set; }

        public ModuleCode? EntityType { get; set; }

        public bool IncludeApprovalPathItems { get; set; }

        public bool SortApprovalItems { get; set; }
    }
}
