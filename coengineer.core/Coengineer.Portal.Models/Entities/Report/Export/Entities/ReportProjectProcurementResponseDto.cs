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
    }
}
