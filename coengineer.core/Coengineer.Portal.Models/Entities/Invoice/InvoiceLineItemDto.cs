using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class InvoiceLineItemDto : EntityBaseDto
    {
        public Guid InvoiceId { get; set; }

        public Guid? ItemId { get; set; }

        public InvoiceItemType ItemType { get; set; }

        public string OtherItem { get; set; }

        public string Label { get; set; }

        public string Description { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public AllocationType AccountAllocation { get; set; }

        public ProjectBudgetDto Item { get; set; }

        public decimal Amount => UnitPrice * Quantity;

        public string DisplayedItem => !string.IsNullOrEmpty(Description) ? Description :
            ItemId.HasValue ? $"{Item?.Code}: {Item?.Name}" : OtherItem;
    }
}
