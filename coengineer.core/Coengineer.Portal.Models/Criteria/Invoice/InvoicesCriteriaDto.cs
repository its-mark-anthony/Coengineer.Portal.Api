using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class InvoicesCriteriaDto : BaseFilterCriteria
    {
        public string OrderReference { get; set; }

        public string Title { get; set; }

        public string InvoiceNo { get; set; }

        public string InvoiceTo { get; set; }

        public Instant? InvoiceDate { get; set; }

        public Instant? PaymentDate { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public IEnumerable<InvoiceStatus> Statuses { get; set; }

        public IEnumerable<ApprovalStatus> ApprovalStatuses { get; set; }
    }
}