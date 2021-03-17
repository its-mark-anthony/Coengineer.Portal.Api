using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemCreateDto
    {
        public Guid ApproverId { get; set; }

        public ActivationStatus Status { get; set; } = ActivationStatus.Active;
    }
}
