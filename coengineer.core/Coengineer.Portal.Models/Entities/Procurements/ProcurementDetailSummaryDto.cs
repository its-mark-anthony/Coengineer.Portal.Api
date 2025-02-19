using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementDetailSummaryDto : EntityApprovalBaseDto
    {
        public string OrderNo { get; set; }
        public DateOnly OrderDate { get; set; }
        public DateOnly DeliveryDate { get; set; }
        public string Description { get; set; }
        public decimal TotalAmount { get; set; }
    }
}