using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementItemUpdateDto
    {
        [PropertyRequired]
        public Guid BudgetId { get; set; }

        public string Description { get; set; }

        public AllocationType AccountAllocation { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public DeliveryStatus Status { get; set; }
    }
}
