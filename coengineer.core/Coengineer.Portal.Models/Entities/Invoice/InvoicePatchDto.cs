using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class InvoicePatchDto : IPatchable
    {
        public string Title { get; set; }

        public string OrderReference { get; set; }

        public string InvoiceTo { get; set; }

        public DateOnly? PaymentDate { get; set; }

        public DateOnly? InvoiceDate { get; set; }

        public Guid? InvoiceToContactId { get; set; }

        public InvoiceStatus? Status { get; set; }

        public decimal? Retention { get; set; }

        public decimal? Forecast { get; set; }
    }
}
