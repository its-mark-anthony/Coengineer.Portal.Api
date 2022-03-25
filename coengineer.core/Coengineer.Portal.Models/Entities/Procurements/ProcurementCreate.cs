using Coengineer.Portal.Shared;
using NodaTime;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProcurementCreate : JobReferenceDto
    {
        [PropertyRequired]
        public string OrderNo { get; set; }

        [PropertyRequired]
        public Guid EntityId { get; set; }

        [PropertyRequired]
        public EntityType EntityType { get; set; }

        public bool IsApplyGst { get; set; }

        [PropertyRequired]
        public Instant OrderDate { get; set; }

        [PropertyRequired]
        public Instant DeliveryDate { get; set; }

        public string Description { get; set; }

        public IEnumerable<ProcurementItemSaveDto> ProcurementItems { get; set; }

        public DeliveryDto Delivery { get; set; }

        public VendorSaveDto Vendor { get; set; }
    }
}
