using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectClientPurchaseOrderCriteriaDto : BaseFilterCriteria
    {
        public Guid? ProjectId { get; set; }

        public IEnumerable<Guid> ProjectIds { get; set; }

        public string PurchaseOrderNo { get; set; }

        public string Description { get; set; }

        public IEnumerable<ActionStatus> Statuses { get; set; }
    }
}
