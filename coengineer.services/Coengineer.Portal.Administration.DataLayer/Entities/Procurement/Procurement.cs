using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Procurement : DbEntityBase
    {
        public string OrderNo { get; set; }

        public bool IsApplyGst { get; set; }

        public Instant OrderDate { get; set; }

        public Instant DeliveryDate { get; set; }

        public string Description { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public virtual ICollection<ProcurementLineItem> LineItems { get; set; }

        public Guid DeliveryId { get; set; }

        public Guid VendorId { get; set; }

        public virtual Delivery Delivery { get; set; }

        public virtual Vendor Vendor { get; set; }

        public virtual Project Project { get; set; }

        [NotMapped]
        public ApprovalHistory LatestHistory => ApprovalHistories?
            .GroupBy(history => history.EntityId)
            .Select(group => group.Where(items => group.Max(groupMax => groupMax.BatchNumber) == items.BatchNumber)
                                          .OrderByDescending(item => item.CreatedOn)?
                                          .FirstOrDefault())
            .FirstOrDefault();

        [NotMapped]
        public ApprovalStatus ApprovalStatus => LatestHistory?.EntityStatus ?? ApprovalStatus.None;

        public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; }

        public virtual ICollection<EntityModuleApprovalPath> EntityModuleApprovalPaths { get; set; }
    }
}
