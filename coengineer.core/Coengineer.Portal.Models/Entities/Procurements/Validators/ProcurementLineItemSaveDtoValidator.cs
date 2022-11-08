using FluentValidation;

namespace Coengineer.Portal.Models
{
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