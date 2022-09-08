using System.Collections.Generic;
using System.ComponentModel;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ReportProjectInvoiceResponseDto
    {
        [DisplayName("Order Reference")]
        public string OrderReference { get; set; }

        [DisplayName("Invoice Number")]
        public string InvoiceNumber { get; set; }

        [DisplayName("Payment Due")]
        public Instant? PaymentDue { get; set; }

        [DisplayName("Invoice Date")]
        public Instant? InvoiceDate{ get; set; }

        [DisplayName("Invoice To")]
        public string InvoiceTo { get; set; }

        [DisplayName("Invoice To Address")]
        public string InvoiceToAddress { get; set; }

        [DisplayName("Payment")]
        public decimal Payment { get; set; }

        [DisplayName("Gst Percent")]
        public decimal GstPercent { get; set; }

        [DisplayName("Line Items")]
        public ICollection<InvoiceLineItemDto> LineItems { get; set; }

        [DisplayName("Sub Total")]
        public decimal SubTotalAmount { get; set; }

        [DisplayName("Total GST")]
        public decimal TotalGSTAmount { get; set; }

        [DisplayName("Invoice Total")]
        public decimal InvoiceTotalAmount { get; set; }
    }
}
