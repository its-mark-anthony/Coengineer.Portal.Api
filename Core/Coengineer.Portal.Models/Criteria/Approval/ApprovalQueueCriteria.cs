using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ApprovalQueueCriteria : EntityBaseCriteria
    {
        public Guid? ApproverUserId { get; set; }
        
        public bool Others { get; set; }

        public ModuleCode EntityType { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }
    }
}
