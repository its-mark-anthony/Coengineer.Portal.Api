using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class InvoiceCreateDto : InvoiceUpdateDto
    {
        public string InvoiceNo { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public string OrderReference { get; set; }

        public DateOnly? InvoiceDate { get; set; }
    }
}
