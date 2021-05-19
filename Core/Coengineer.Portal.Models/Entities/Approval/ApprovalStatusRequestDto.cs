using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalStatusRequestDto
    {
        public Guid EntityId { get; set; }

        // TODO(apascual): Change this to EntityType
        public ModuleCode EntityType { get; set; }
    }
}
