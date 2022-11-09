using Coengineer.Portal.Shared;
using System;
using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class ProcurementLineItemSaveDto
    {
        public Guid ItemId { get; set; }

        [DefaultValue(null)]
        public ProcurementItemType? ItemType { get; set; }

        public string Description { get; set; }

        [DefaultValue(null)]
        public AllocationType? AccountAllocation { get; set; }

        [DefaultValue(0)]
        public int Quantity { get; set; }

        [DefaultValue(0)]
        public decimal UnitPrice { get; set; }

        [DefaultValue(DeliveryStatus.None)]
        public DeliveryStatus Status { get; set; }
    }
}
