using System;

namespace Coengineer.Portal.Models
{
    public class InvoiceDetailSummaryDto : EntityApprovalBaseDto
    {
        public string Title { get; set; }
        public string OrderReference { get; set; }
        public string InvoiceNo { get; set; }
        public DateOnly? PaymentDate { get; set; }
        public string InvoiceTo { get; set; }
        public decimal TotalAmount { get; set; }
    }
}