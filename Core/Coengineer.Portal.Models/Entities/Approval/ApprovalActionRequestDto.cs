using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalActionRequestDto
    {
        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public ApprovalAction Action { get; set; }
    }
}
