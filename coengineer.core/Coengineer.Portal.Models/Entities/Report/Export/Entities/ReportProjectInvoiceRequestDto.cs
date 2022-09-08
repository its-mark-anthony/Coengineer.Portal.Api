using System;
using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class ReportProjectInvoiceRequestDto : IReportBaseDto
    {
        [DisplayName("Invoice")]
        public Guid InvoiceId { get; set; }
    }
}
