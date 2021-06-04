using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalQueueDto
    {
        public string UserFullName { get; set; }

        public Guid EntityId { get; set; }

        public ModuleCode EntityType { get; set; }

        public dynamic EntityObject { get; set; }

        public ApprovalStatus ApprovalStatus { get; set; }

        public Guid? PreviousApproverId { get; set; }

        public string PreviousApprover { get; set; }

        public Guid? NextApproverId { get; set; }

        public string NextApprover { get; set; }

        public bool isPendingOnOthers { get; set; }
    }
}
