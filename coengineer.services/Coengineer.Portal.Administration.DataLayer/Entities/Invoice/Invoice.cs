using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Invoice : DbEntityBase
    {
        public string Title { get; set; }

        public string InvoiceNo { get; set; }

        public string InvoiceTo { get; set; }

        public Guid? InvoiceToContactId { get; set; }

        public string OrderReference { get; set; }

        public Instant? InvoiceDate { get; set; }

        public Instant? PaymentDate { get; set; }

        public InvoiceStatus Status { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public virtual ICollection<InvoiceLineItem> LineItems { get; set; }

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
        public virtual ICollection<ApprovalHistory> ApprovalHistories { get; set; }

        [NotMapped]
        public virtual ICollection<EntityModuleApprovalPath> EntityModuleApprovalPaths { get; set; }

        [NotMapped]
        public virtual Contact Contact { get; set; }
    }
}
