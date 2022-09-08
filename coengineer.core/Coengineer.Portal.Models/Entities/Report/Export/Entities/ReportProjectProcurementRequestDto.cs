using System;
using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class ReportProjectProcurementRequestDto : IReportBaseDto
    {
        [DisplayName("Procurement")]
        public Guid ProcurementId { get; set; }
    }
}
