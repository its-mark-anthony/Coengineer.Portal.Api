using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class InvoiceLineItemPatchDto : IPatchable
    {

        public Guid? ItemId { get; set; }

        public InvoiceItemType? ItemType { get; set; }

        public string Label { get; set; }

        public string Description { get; set; }

        public decimal? Quantity { get; set; }

        public decimal? UnitPrice { get; set; }

        public AllocationType? AccountAllocation { get; set; }
    }
}
