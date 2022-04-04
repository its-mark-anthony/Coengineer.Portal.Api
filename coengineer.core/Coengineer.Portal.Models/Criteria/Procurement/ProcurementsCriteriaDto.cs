using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProcurementsCriteriaDto : BaseFilterCriteria
    {
        public string OrderNo { get; set; }

        public string Description { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public IEnumerable<Guid> EntityIds { get; set; }

        public bool IncludeDetails { get; set; }
    }
}