using Coengineer.Portal.Shared;
using FluentValidation;
using System;
using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class ProcurementLineItemSaveDto
    {
        public Guid? Id { get; set; }

        public Guid ItemId { get; set; }

        [DefaultValue(null)]
        public ProcurementItemType? ItemType { get; set; }

        public string Description { get; set; }

        [DefaultValue(null)]
        public AllocationType? AccountAllocation { get; set; }

        [DefaultValue(0)]
        public int Quantity { get; set; }

        [DefaultValue(0)]
        public decimal UnitPrice { get; set; }

        [DefaultValue(DeliveryStatus.None)]
        public DeliveryStatus Status { get; set; }
    }

    public class ProcurementLineItemSaveDtoValidator : AbstractValidator<ProcurementLineItemSaveDto>
    {
        public ProcurementLineItemSaveDtoValidator()
        {
            RuleFor(x => x.ItemId).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.ItemType).NotEmpty().WithMessage("Line item type must be assigned.");
            RuleFor(x => x.AccountAllocation).NotEmpty().WithMessage("Account allocation must be assigned.");
        }
    }
}
