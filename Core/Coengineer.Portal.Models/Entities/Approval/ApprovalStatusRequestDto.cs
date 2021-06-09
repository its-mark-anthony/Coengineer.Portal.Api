using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalStatusRequestDto
    {
        public Guid EntityId { get; set; }

        public ModuleCode EntityType { get; set; }
    }
}
