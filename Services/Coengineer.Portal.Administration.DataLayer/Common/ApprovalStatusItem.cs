using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalStatusItem
    {
        public Guid EntityId { get; set; }

        public ModuleCode EntityType { get; set; }

        public ApprovalStatus Status { get; set; }

        public Guid? PreviousApproverId { get; set; }

        public string PreviousApprover { get; set; }

        public Guid? NextApproverId { get; set; }

        public string NextApprover { get; set; }
    }
}
