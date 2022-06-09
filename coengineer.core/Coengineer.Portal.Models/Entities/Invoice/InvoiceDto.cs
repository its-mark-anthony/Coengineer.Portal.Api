using System.Collections.Generic;
using System.Linq;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class InvoiceDto : InvoiceSummaryDto
    {
        public Instant? InvoiceDate { get; set; }

        public decimal TotalAmount =>
            InvoiceLineItems?.Sum(details => details.Amount) ?? 0M;

        public ICollection<InvoiceLineItemDto> InvoiceLineItems { get; set; }

        public CompanyDto Company { get; set; }
    }
}