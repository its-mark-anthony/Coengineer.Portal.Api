using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Invoice : DbEntityBase
    {
        public string Title { get; set; }

        public string InvoiceNo { get; set; }

        public string InvoiceTo { get; set; }

        public Guid? InvoiceToContactId { get; set; }

        public string OrderReference { get; set; }

        public DateOnly? InvoiceDate { get; set; }

        public DateOnly? PaymentDate { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public Guid? VendorId { get; set; }

        public decimal? Retention { get; set; }

        public decimal? Forecast { get; set; }

        public bool IsDeleted { get; set; }

        /* Navigations */
        public virtual ICollection<InvoiceLineItem> LineItems { get; set; }

        public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; }

        public virtual ICollection<EntityModuleApprovalPath> EntityModuleApprovalPaths { get; set; }

        public virtual Contact Contact { get; set; }

        public virtual Project Project { get; set; }

        public virtual InvoiceVendor Vendor { get; set; }

        public virtual ICollection<Attachment> Attachments { get; set; }

        public virtual ICollection<InvoiceStatusHistory> StatusHistories { get; set; }

        /* NotMapped Properties */
        [NotMapped]
        public ApprovalHistory LatestHistory => ApprovalHistories?
            .GroupBy(history => history.EntityId)
            .Select(group => group.Where(items => group.Max(groupMax => groupMax.BatchNumber) == items.BatchNumber)
                                  .OrderByDescending(item => item.CreatedOn)?
                                  .FirstOrDefault())
            .FirstOrDefault();

        [NotMapped]
        public ApprovalStatus ApprovalStatus => LatestHistory?.EntityStatus ?? ApprovalStatus.None;

        [NotMapped]
        public decimal TotalAmount => LineItems?.Sum(item => item.UnitPrice * item.Quantity) ?? 0M;
    }
}
