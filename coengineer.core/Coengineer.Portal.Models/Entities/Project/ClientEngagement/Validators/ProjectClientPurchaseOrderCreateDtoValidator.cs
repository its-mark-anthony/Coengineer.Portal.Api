using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectClientPurchaseOrderCreateDtoValidator : AbstractValidator<ProjectClientPurchaseOrderCreateDto>
    {
        public ProjectClientPurchaseOrderCreateDtoValidator()
        {
            RuleFor(x => x.PurchaseOrderNo).NotEmpty();
            RuleFor(x => x.OrderDate).NotEmpty();
            RuleFor(x => x.Status).NotEmpty();
        }
    }
}