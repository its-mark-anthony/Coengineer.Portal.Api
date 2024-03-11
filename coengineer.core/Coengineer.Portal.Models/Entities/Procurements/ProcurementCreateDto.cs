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
            RuleFor(x => x.OrderNo).NotEmpty();
            RuleFor(x => x.EntityId).NotEmpty();
            RuleFor(x => x.EntityType).NotEmpty();
            RuleFor(x => x.OrderDate).NotEmpty();
            RuleFor(x => x.DeliveryDate).NotEmpty()
                .GreaterThanOrEqualTo(x => x.OrderDate).WithMessage("Delivery Date must be after Order Date");
            RuleFor(x => x.ProcurementVendorDetails).SetValidator(x => new ProcurementVendorSaveDtoValidator());
            RuleFor(x => x.ProcurementContactDetails).SetValidator(new ProcurementContactSaveDtoValidator());
            RuleForEach(x => x.LineItems).SetValidator(x => new ProcurementLineItemSaveDtoValidator());
            RuleFor(x => x.CurrencyId).NotEmpty().NotEqual(Guid.Empty);
        }
    }
}
