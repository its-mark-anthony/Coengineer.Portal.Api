using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ApprovalQueueCriteriaDto : EntityBaseCriteria
    {
        public bool Others { get; set; }

        public bool IncludeOthersApproval { get; set; }

        public Guid? EntityReferenceId { get; set; }

        public EntityType EntityType { get; set; }

        public EntityType TargetEntityType { get; set; }

        public string UserName { get; set; }

        public Instant? DateFrom { get; set; }

        public Instant? DateTo { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

    }
}
