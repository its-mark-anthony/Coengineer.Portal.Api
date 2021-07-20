using System;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemUpdateDto : IActivable
    {
        public Guid ApproverId { get; set; }

        public bool IsActive { get; set; }
    }
}
