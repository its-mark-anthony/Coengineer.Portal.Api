using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ApprovalHistory : DbEntityIdBase
    {
        public Guid UserId { get; set; }

        public Guid? ApproverId { get; set; }

        public Guid? EntityReferenceId { get; set; }

        public Guid EntityId { get; set; }

        public ApprovalStatus EntityStatus { get; set; }

        public ApprovalAction ActionStatus { get; set; }

        public string Comment { get; set; }

        public EntityType TargetEntityType { get; set; }

        public int BatchNumber { get; set; }

        public Guid? CreatorId { get; set; }

        public string CreatedBy { get; set; }

        public Instant CreatedOn { get; set; }

        public string NextApprover { get; set; }

        public Guid? NextApproverId { get; set; }

        public virtual User User { get; set; }

        public virtual Approver Approver { get; set; }

        public virtual ICollection<ApprovalHistoryStatus> ApprovalStatuses { get; set; }

        [NotMapped]
        public ApprovalHistoryStatus LatestStatus => ApprovalStatuses?
            .OrderByDescending(item => item.CreatedOn)?.FirstOrDefault();
    }
}
