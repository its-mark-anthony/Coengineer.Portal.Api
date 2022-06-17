using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ProjectApprovalPathSaveDto
    {
        public Guid? Id { get; set; }

        public EntityType EntityType { get; set; }

        public Guid EntityId { get; set; }

        public Guid ApprovalPathId { get; set; }

        public Guid ModuleId { get; set; }
    }
}
