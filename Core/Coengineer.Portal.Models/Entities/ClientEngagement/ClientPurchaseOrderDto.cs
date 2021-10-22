using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ClientPurchaseOrderDto : EntityBaseDto
    {
        public Guid ClientEngagementId { get; set; }

        public string PurchaseOrderNo { get; set; }

        public string Description { get; set; }

        public Instant OrderDate { get; set; }

        public Instant? DueDate { get; set; }

        public decimal OrderValue { get; set; }

        public ActionStatus Status { get; set; }
    }
}
