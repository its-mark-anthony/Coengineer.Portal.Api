using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProcurementLineItemPatchDto : IPatchable
    {
        public ProcurementItemType? ItemType { get; set; }

        public string Description { get; set; }

        public AllocationType? AccountAllocation { get; set; }

        public decimal? Quantity { get; set; }

        public decimal? UnitPrice { get; set; }

        public DeliveryStatus? Status { get; set; }
    }
}
