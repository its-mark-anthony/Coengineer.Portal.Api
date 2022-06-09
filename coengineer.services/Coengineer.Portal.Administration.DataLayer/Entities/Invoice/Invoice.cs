using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Invoice : DbEntityBase
    {
        public string Title { get; set; }

        public string InvoiceNo { get; set; }

        public Guid? InvoiceToId { get; set; }

        public string OrderReference { get; set; }

        public Instant? InvoiceDate { get; set; }

        public Instant? PaymentDate { get; set; }

        public InvoiceStatus Status { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public virtual Company Company { get; set; }

        public virtual ICollection<InvoiceLineItem> InvoiceLineItems { get; set; }
    }
}
