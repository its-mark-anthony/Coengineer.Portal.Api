using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectClientPurchaseOrderUpdateDtoValidator : AbstractValidator<ProjectClientPurchaseOrderUpdateDto>
    {
        public ProjectClientPurchaseOrderUpdateDtoValidator()
        {
            RuleFor(x => x.PurchaseOrderNo).NotEmpty();
            RuleFor(x => x.OrderDate).NotEmpty();
            RuleFor(x => x.Status).NotEmpty();
        }
    }
}