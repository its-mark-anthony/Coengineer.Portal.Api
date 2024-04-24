using System;
using System.Collections.Generic;

using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportProjectProcurementRequestDto : IReportBaseDto
    {
        public Guid? ProcurementId { get; set; }

        public string ProjectName { get; set; }

        public string ProjectCode { get; set; }

        public string OrderNo { get; set; }

        public string Description { get; set; }

        public string SupplierName { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public IEnumerable<ApprovalStatus> Statuses { get; set; }

        public ProcurementStatus? ProcurementStatus { get; set; }

        public Paging Paging { get; set; }

        public Sorting Sorting { get; set; }

        public DateOnlyRange Period { get; set; }

    }
}
