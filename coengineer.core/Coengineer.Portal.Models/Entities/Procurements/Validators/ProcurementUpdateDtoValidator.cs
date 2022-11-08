using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProcurementUpdateDtoValidator : AbstractValidator<ProcurementUpdateDto>
    {
        public ProcurementUpdateDtoValidator()
        {
            RuleFor(x => x.OrderDate).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.DeliveryDate).NotEmpty().WithMessage("Cannot be blank.")
                .GreaterThanOrEqualTo(x => x.OrderDate).WithMessage("Delivery Date must be after Order Date.");
            RuleFor(x => x.Delivery).SetValidator(new DeliverySaveDtoValidator());
            RuleForEach(x => x.LineItems).SetValidator(new ProcurementLineItemSaveDtoValidator());
        }
    }
}