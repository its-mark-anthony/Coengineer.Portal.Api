using Coengineer.Portal.Shared;
using NodaTime;
using System;

namespace Coengineer.Portal.Models
{
    public class InvoicePatchDto : IPatchable
    {
        public string Title { get; set; }

        public string InvoiceTo { get; set; }

        public Instant? PaymentDate { get; set; }

        public Guid? InvoiceToContactId { get; set; }
    }
}
