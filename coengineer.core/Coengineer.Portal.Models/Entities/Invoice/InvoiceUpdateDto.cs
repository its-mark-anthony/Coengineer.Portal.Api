using System;

namespace Coengineer.Portal.Models
{
    public class InvoiceUpdateDto
    {
        public string Title { get; set; }

        public Guid? InvoiceToId { get; set; }
    }
}