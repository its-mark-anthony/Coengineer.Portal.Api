using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApprovalQueueCriteria : EntityBaseCriteria
    {
        public Guid? ApproverUserId { get; set; }
        
        public bool Others { get; set; }

        public ModuleCode EntityType { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }
    }
}
