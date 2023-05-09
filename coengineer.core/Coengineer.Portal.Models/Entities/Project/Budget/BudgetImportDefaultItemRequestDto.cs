using Coengineer.Portal.Shared;
using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class BudgetImportDefaultItemRequestDto
    {
        public BudgetType Type { get; set; }
    }

    public class BudgetImportDefaultItemRequestDtoValidator : AbstractValidator<BudgetImportDefaultItemRequestDto>
    {
        public BudgetImportDefaultItemRequestDtoValidator()
        {
            RuleFor(x => x.Type).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}
