using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemCreateDto : IActivable
    {
        public Guid ApproverId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
