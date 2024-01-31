using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Procurement : DbEntityBase
    {
        public string OrderNo { get; set; }

        public bool IsApplyGst { get; set; }

        public DateOnly OrderDate { get; set; }

        public DateOnly DeliveryDate { get; set; }

        public string Description { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public virtual ICollection<ProcurementLineItem> LineItems { get; set; }

        public Guid DeliveryId { get; set; }

        public Guid VendorId { get; set; }

        public Guid? CurrencyId { get; set; }

        public virtual Currency Currency { get; set; }

        public virtual Delivery Delivery { get; set; }

        public virtual ProcurementVendor Vendor { get; set; }

        public virtual Project Project { get; set; }

        public virtual ICollection<Attachment> Attachments { get; set; }

        public virtual ICollection<ProcurementRequestor> Requestors { get; set; }

        public virtual ICollection<ProcurementVendorInvoice> VendorInvoices { get; set; }

        public virtual ICollection<ProcurementStatusHistory> StatusHistories { get; set; }

        [NotMapped]
        public ApprovalHistory LatestHistory => ApprovalHistories?
            .GroupBy(history => history.EntityId)
            .Select(group => group.Where(items => group.Max(groupMax => groupMax.BatchNumber) == items.BatchNumber)
                                          .OrderByDescending(item => item.CreatedOn)?
                                          .FirstOrDefault())
            .FirstOrDefault();

        [NotMapped]
        public ApprovalStatus LatestStatus => LatestHistory?.EntityStatus ?? ApprovalStatus.None;

        [NotMapped]
        public bool IsPartialOrDelivered => !LineItems?
            .Any(item => item.Status == DeliveryStatus.Draft || item.Status == DeliveryStatus.None) ?? false; 

        [NotMapped]
        public ApprovalStatus ApprovalStatus => (LatestStatus == ApprovalStatus.Approved && IsPartialOrDelivered) ?
            ApprovalStatus.Delivered : LatestStatus;


        public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; }

        public virtual ICollection<EntityModuleApprovalPath> EntityModuleApprovalPaths { get; set; }
    }
}
