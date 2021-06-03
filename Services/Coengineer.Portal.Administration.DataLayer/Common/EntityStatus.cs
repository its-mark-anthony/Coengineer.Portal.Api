using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    [Obsolete("Use ApprovalStatus class instead")]
    public class EntityStatus
    {
        public Guid EntityId { get; set; }

        public ApprovalStatus Status { get; set; }

        public Guid? PendingApproverUserId { get; set; }

        public string PendingApproverName { get; set; }

        public Guid? LastApproverUserId { get; set; }

        public string LastApproverName { get; set; }

        public bool IsForFinalApprove { get; set; }
    }
}
