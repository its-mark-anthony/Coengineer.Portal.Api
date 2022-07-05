using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class InvoicePatchDto : IPatchable
    {
        public string Title { get; set; }

        public Guid? InvoiceToId { get; set; }
    }
}
