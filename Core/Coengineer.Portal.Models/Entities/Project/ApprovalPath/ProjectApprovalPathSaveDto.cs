using System;

namespace Coengineer.Portal.Models
{
    public class ProjectApprovalPathSaveDto
    {
        public Guid? Id { get; set; }

        public Guid ApprovalPathId { get; set; }

        public Guid ModuleId { get; set; }
    }
}
