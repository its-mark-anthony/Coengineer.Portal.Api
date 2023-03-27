using Coengineer.Portal.Shared;
using FluentValidation;
using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementCreateDto : ProcurementUpdateDto
    {
        public string OrderNo { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }
    }

    public class ProcurementCreateDtoValidator : AbstractValidator<ProcurementCreateDto>
    {
        public ProcurementCreateDtoValidator()
        {
            RuleFor(x => x.OrderNo).NotEmpty().WithMessage("Order No. Cannot be blank.");
            RuleFor(x => x.EntityId).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.EntityType).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.OrderDate).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.DeliveryDate).NotEmpty().WithMessage("Cannot be blank.")
                .GreaterThanOrEqualTo(x => x.OrderDate).WithMessage("Delivery Date must be after Order Date");
            RuleFor(x => x.Vendor).SetValidator(x => new VendorSaveDtoValidator());
            RuleFor(x => x.Delivery).SetValidator(x => new DeliverySaveDtoValidator());
            RuleForEach(x => x.LineItems).SetValidator(x => new ProcurementLineItemSaveDtoValidator());
        }
    }
}
