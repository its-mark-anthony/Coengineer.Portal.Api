using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementDetailSummaryDto : EntityApprovalBaseDto
    {
        public string ProjectName { get; set; }
        public string OrderNo { get; set; }
        public DateOnly OrderDate { get; set; }
        public DateOnly DeliveryDate { get; set; }
        public string Description { get; set; }
        public string SupplierName { get; set; }
        public string CurrencyCode { get; set; }
        public decimal TotalItemAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalGst { get; set; }
    }
}