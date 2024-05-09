using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class ReportProjectInvoiceResponseDto
    {
        [DisplayName("Order Reference")]
        public string OrderReference { get; set; }

        [DisplayName("Invoice Number")]
        public string InvoiceNumber { get; set; }

        [DisplayName("Payment Due")]
        public DateOnly? PaymentDue { get; set; }

        [DisplayName("Invoice Date")]
        public DateOnly? InvoiceDate { get; set; }

        [DisplayName("Invoice To")]
        public string InvoiceTo { get; set; }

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

        [DisplayName("Vendor")]
        public InvoiceVendorDto Vendor { get; set; }

        public AttachmentDto CompanyLogo { get; set; }
    }
}
