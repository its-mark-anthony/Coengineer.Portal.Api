using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProcurementsCriteriaDto : BaseFilterCriteria
    {
        public IEnumerable<Guid> ProjectIds { get; set; }

        public string ProjectName { get; set; }

        public string ProjectCode { get; set; }

        public string OrderNo { get; set; }

        public string Description { get; set; }

        public string SupplierName { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public IEnumerable<ProcurementStatus> ProcurementStatuses { get; set; }

        public DateOnlyRange Period { get; set; }
    }
}