using System;
using System.Collections.Generic;
using System.ComponentModel;

using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ReportProjectProcurementResponseDto
    {
        [DisplayName("Order No")]
        public string OrderNo { get; set; }

        [DisplayName("Order Date")]
        public DateOnly? OrderDate { get; set; }

        [DisplayName("Delivery Date")]
        public DateOnly? DeliveryDate { get; set; }

        [DisplayName("Description")]
        public string Description { get; set; }

        [DisplayName("Contact")]
        public ProcurementContactDto Contact { get; set; }

        [DisplayName("Vendor")]
        public ProcurementVendorDto Vendor { get; set; }

        [DisplayName("GST Percent")]
        public decimal GSTPercent { get; set; }

        [DisplayName("Line Items")]
        public ICollection<ProcurementLineItemDto> LineItems { get; set; }

        [DisplayName("Sub Total")]
        public decimal SubTotalAmount { get; set; }

        [DisplayName("Total GST")]
        public decimal TotalGSTAmount { get; set; }

        [DisplayName("Order Total")]
        public decimal OrderTotalAmount { get; set; }

        [DisplayName("Currency")]
        public CurrencyDto Currency { get; set; }

        // For CSV Export
        [DisplayName("Project")]
        public string Project { get; set; }

        [DisplayName("Total Amount")]
        public string TotalAmount { get; set; }

        [DisplayName("Total GST")]
        public string TotalGST { get; set; }

        [DisplayName("Supplier Name")]
        public string SupplierName { get; set; }

        [DisplayName("Status")]
        public string Status { get; set; }

        public AttachmentDto CompanyLogo { get; set; }
    }
}
