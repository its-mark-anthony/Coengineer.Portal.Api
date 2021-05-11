using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class EntityStatus
    {
        public Guid EntityId { get; set; }

        public ApprovalStatus Status { get; set; }

        public Guid? PendingApproverId { get; set; }

        public string PendingApproverName { get; set; }

        public Guid? LastApproverId { get; set; }

        public string LastApproverName { get; set; }

        public bool IsForFinalApprove { get; set; }
    }
}
