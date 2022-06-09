using System;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class InvoiceSummaryDto : EntityBaseDto
    {
        public string OrderReference { get; set; }

        public string InvoiceNo { get; set; }

        public Instant? PaymentDate { get; set; }

        public string InvoiceTo { get; set; }

        public Guid? InvoiceToId { get; set; }

        public string Title { get; set; }

        public InvoiceStatus Status { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }
    }
}
