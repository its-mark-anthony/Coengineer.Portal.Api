using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProcurementUpdateDto
    {
        [PropertyRequired]
        public string OrderNo { get; set; }

        [PropertyRequired]
        public decimal Value { get; set; }

        public bool ApplyGst { get; set; }

        [PropertyRequired]
        public Instant OrderDate { get; set; }

        [PropertyRequired]
        public Instant DeliveryDate { get; set; }

        public string Description { get; set; }

        [PropertyRequired]
        public Guid EntityId { get; set; }

        [PropertyRequired]
        public EntityType EntityType { get; set; }

    }
}
