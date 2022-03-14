using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalStatusDto
    {
        public Guid EntityId { get; set; }

        public ModuleCode EntityType { get; set; }

        public ApprovalStatus Status { get; set; }

        public ApprovalProcessorDto ApprovalProcessor { get; set; }
    }
}
