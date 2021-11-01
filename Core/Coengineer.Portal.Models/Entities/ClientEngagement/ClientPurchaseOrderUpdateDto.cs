using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ClientPurchaseOrderUpdateDto
    {
        public string Description { get; set; }

        public Instant? DueDate { get; set; }

        public decimal? OrderValue { get; set; }

        [PropertyRequired]
        public ActionStatus Status { get; set; }
    }
}
