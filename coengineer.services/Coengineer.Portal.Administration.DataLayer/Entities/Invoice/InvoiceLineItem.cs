using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class InvoiceLineItem : DbEntityBase
    {
        public Guid InvoiceId { get; set; }

        public Guid? ItemId { get; set; }

        public InvoiceItemType ItemType { get; set; }

        public string Label { get; set; }
        
        public string Description { get; set; } // title

        public string OtherItem { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public AllocationType AccountAllocation { get; set; }

        public virtual Invoice Invoice { get; set; }

        public virtual ProjectBudget Item { get; set; }
    }
}
