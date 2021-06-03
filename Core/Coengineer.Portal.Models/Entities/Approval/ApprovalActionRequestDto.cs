using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalActionRequestDto
    {
        public Guid? UserId { get; set; }       // This should be populated during Draft / Submit

        public Guid EntityId { get; set; }

        public ModuleCode EntityType { get; set; }

        public ApprovalAction Action { get; set; }

        public string Comment { get; set; }
    }
}
