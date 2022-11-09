using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectClientPurchaseOrderCreateDtoValidator : AbstractValidator<ProjectClientPurchaseOrderCreateDto>
    {
        public ProjectClientPurchaseOrderCreateDtoValidator()
        {
            RuleFor(x => x.PurchaseOrderNo).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.OrderDate).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.Status).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}