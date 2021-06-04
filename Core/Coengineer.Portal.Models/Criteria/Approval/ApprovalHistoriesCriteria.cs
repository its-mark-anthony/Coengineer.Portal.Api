using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalHistoriesCriteria : EntityBaseCriteria
    {
        public Guid? EntityId { get; set; }

        public Guid? UserId { get; set; }

        public ModuleCode? ModuleCode { get; set; }

        public bool LatestHistoryOnly { get; set; }



        public ApprovalStatus? EntityStatus { get; set; }

        public Guid? ApproverId { get; set; }

        public bool LatestBatchOnly { get; set; }

        public IEnumerable<Guid> UserIds { get; set; }

        public IEnumerable<Guid> EntityIds { get; set; }

        public IEnumerable<Guid> ApproverIds { get; set; }

        public IEnumerable<ApprovalStatus> EntityStatuses { get; set; }

        public IEnumerable<ApprovalAction> ActionStatuses { get; set; }
    }
}
