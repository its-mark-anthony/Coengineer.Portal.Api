using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ClientPurchaseOrderCreateDto
    {
        [PropertyRequired]
        public string PurchaseOrderNo { get; set; }

        public string Description { get; set; }

        [PropertyRequired]
        public Instant? OrderDate { get; set; }

        public Instant? DueDate { get; set; }

        public decimal? OrderValue { get; set; }

        [PropertyRequired]
        public ActionStatus Status { get; set; }
    }
}
