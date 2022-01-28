using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Accounting.DataLayer
{
    public class Procurement : DbEntityBase
    {
        public string OrderNo { get; set; }

        public decimal Value { get; set; }

        public bool ApplyGst { get; set; }

        public Instant OrderDate { get; set; }

        public Instant DeliveryDate { get; set; }

        public string Description { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public virtual ICollection<ProcurementDetail> ProcurementDetails { get; set; }

        public Guid? DeliveryId { get; set; }

        public virtual Delivery Delivery { get; set; }

        public Guid? VendorId { get; set; }

        public virtual Vendor Vendor { get; set; }

    }
}
