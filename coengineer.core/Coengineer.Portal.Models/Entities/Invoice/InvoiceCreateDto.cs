using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class InvoiceCreateDto : InvoiceUpdateDto
    {
        public string InvoiceNo { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public string OrderReference { get; set; }

        public Instant? InvoiceDate { get; set; }

        public IEnumerable<InvoiceLineItemSaveDto> LineItems { get; set; }
    }
}
