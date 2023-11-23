using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementLineItemDto : EntityBaseDto
    {
        public Guid ProcurementId { get; set; }

        public Guid ItemId { get; set; }

        public ProcurementItemType ItemType { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public AllocationType AccountAllocation { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public DeliveryStatus Status { get; set; }

        public decimal TotalAmount => UnitPrice * Quantity;

        public string DisplayedItem => !string.IsNullOrEmpty(Description) ? Description : Code;

    }
}
