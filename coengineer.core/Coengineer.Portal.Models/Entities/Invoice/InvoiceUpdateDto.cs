using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class InvoiceUpdateDto
    {
        public string Title { get; set; }

        public string InvoiceTo { get; set; }

        public Instant? PaymentDate { get; set; }

        public Guid? InvoiceToContactId { get; set; }

        public IEnumerable<InvoiceLineItemSaveDto> LineItems { get; set; }
    }
}