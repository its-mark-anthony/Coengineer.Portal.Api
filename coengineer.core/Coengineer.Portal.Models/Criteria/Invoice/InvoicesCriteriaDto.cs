using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class InvoicesCriteriaDto : BaseFilterCriteria
    {
        public string OrderReference { get; set; }

        public string InvoiceNo { get; set; }

        public Guid? EntityId { get; set; }

        public EntityType? EntityType { get; set; }

        public IEnumerable<Guid> EntityIds { get; set; }

        public IEnumerable<InvoiceStatus> Statuses { get; set; }
    }
}