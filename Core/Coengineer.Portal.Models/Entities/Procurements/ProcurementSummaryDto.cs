using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProcurementSummaryDto : EntityBaseDto
    {
        public string OrderNo { get; set; }

        public decimal Value { get; set; }

        public Instant OrderDate { get; set; }

        public Instant DeliveryDate { get; set; }

        public string Description { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public ApprovalStatus Status { get; set; }

        public ApprovalProcessorDto ApprovalProcessor { get; set; }
    }
}
