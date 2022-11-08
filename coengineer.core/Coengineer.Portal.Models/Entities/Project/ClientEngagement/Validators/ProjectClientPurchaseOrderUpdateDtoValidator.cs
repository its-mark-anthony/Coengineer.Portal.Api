using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectClientPurchaseOrderUpdateDtoValidator : AbstractValidator<ProjectClientPurchaseOrderUpdateDto>
    {
        public ProjectClientPurchaseOrderUpdateDtoValidator()
        {
            RuleFor(x => x.PurchaseOrderNo).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.OrderDate).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.Status).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}