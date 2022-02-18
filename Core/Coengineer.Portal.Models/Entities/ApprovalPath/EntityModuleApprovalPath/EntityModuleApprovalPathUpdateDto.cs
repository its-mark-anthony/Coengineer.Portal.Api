using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class EntityModuleApprovalPathUpdateDto 
    {
        [PropertyRequired]
        public Guid? Id { get; set; }

        [PropertyRequired]
        public Guid EntityId { get; set; }

        [PropertyRequired]
        public Guid ApprovalPathId { get; set; }

        [PropertyRequired]
        public Guid ModuleId { get; set; }
    }
}
