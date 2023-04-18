using System;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProcurementLineItem : DbEntityBase
    {
        public Guid ProcurementId { get; set; }

        public Guid ItemId { get; set; }

        public ProcurementItemType ItemType { get; set; }

        public string Description { get; set; }

        public AllocationType AccountAllocation { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public DeliveryStatus Status { get; set; }

        public virtual Procurement Procurement { get; set; }

        [NotMapped]
        public bool IsCompleted =>
            (Procurement?.ApprovalStatus.Equals(ApprovalStatus.Approved) ?? false) &&
            (Status.Equals(DeliveryStatus.Received) || Status.Equals(DeliveryStatus.Partial));

        [NotMapped]
        public bool IsCommitted =>
            (Procurement?.ApprovalStatus.Equals(ApprovalStatus.WaitingForApproval) ?? false) &&
            (Status.Equals(DeliveryStatus.Received) || Status.Equals(DeliveryStatus.Partial));
    }
}
