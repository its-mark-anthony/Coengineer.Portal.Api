using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalHistoriesCriteria : EntityBaseCriteria
    {
        public ModuleCode? ModuleCode { get; set; }

        public ApprovalStatus? Status { get; set; }

        public Guid? EntityId { get; set; }

        public Guid? ApproverId { get; set; }

        public IEnumerable<Guid> EntityIds { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }
    }
}
