using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class InvoicePatchDto : IPatchable
    {
        public string Title { get; set; }

        public string InvoiceTo { get; set; }

        public Instant? PaymentDate { get; set; }
    }
}
