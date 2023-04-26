using Coengineer.Portal.Shared;
using System;
using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class InvoiceLineItemSaveDto
    {
        public Guid? Id { get; set; }

        public string Item { get; set; }

        public Guid? ItemId { get; set; }

        [DefaultValue(InvoiceItemType.None)]
        public InvoiceItemType? ItemType { get; set; }

        public string Description { get; set; }

        [DefaultValue(0)]
        public int Quantity { get; set; }

        [DefaultValue(0)]
        public decimal UnitPrice { get; set; }

        [DefaultValue(AllocationType.None)]
        public AllocationType AccountAllocation { get; set; }
    }
}
