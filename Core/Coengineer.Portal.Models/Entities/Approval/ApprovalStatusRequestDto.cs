using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalStatusRequestDto
    {
        public Guid EntityParentId { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }
    }
}
