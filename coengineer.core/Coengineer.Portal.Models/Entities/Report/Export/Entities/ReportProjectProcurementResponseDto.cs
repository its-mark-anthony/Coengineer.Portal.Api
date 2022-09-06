using System.Collections.Generic;
using System.ComponentModel;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ReportProjectProcurementResponseDto
    {
        [DisplayName("Order No")]
        public string OrderNo { get; set; }

        [DisplayName("Order Date")]
        public Instant? OrderDate { get; set; }

        [DisplayName("Delivery Date")]
        public Instant? DeliveryDate { get; set; }

        [DisplayName("Description")]
        public string Description { get; set; }

        [DisplayName("Delivery")]
        public DeliveryDto Delivery { get; set; }

        [DisplayName("Vendor")]
        public VendorDto Vendor { get; set; }

        [DisplayName("Tax Percent")]
        public decimal TaxPercent { get; set; }

        [DisplayName("Line Items")]
        public ICollection<ProcurementLineItemDto> LineItems { get; set; }

        [DisplayName("Sub Total")]
        public decimal SubTotal { get; set; }

        [DisplayName("GST")]
        public decimal GST { get; set; }

        [DisplayName("Total GST")]
        public decimal TotalGST { get; set; }

        [DisplayName("Order Total")]
        public decimal OrderTotal { get; set; }
    }
}
