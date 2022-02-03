using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProcurementItemUpdateDto
    {
        public string Description { get; set; }

        public AllocationType AccountAllocation { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public DeliveryStatus Status { get; set; }
    }
}
