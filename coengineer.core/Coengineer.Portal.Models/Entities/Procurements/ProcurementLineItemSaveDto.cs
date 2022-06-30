using Coengineer.Portal.Shared;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class ProcurementLineItemSaveDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public Guid ItemId { get; set; }

        [DefaultValue(null)]
        [Required(ErrorMessage = "Line item type must be assigned.")]
        public ProcurementItemType? ItemType { get; set; }

        public string Description { get; set; }

        [DefaultValue(null)]
        [Required(ErrorMessage = "Account allocation must be assigned.")]
        public AllocationType? AccountAllocation { get; set; }

        [DefaultValue(0)]
        public int Quantity { get; set; }

        [DefaultValue(0)]
        public decimal UnitPrice { get; set; }

        [DefaultValue(DeliveryStatus.None)]
        public DeliveryStatus Status { get; set; }
    }
}
