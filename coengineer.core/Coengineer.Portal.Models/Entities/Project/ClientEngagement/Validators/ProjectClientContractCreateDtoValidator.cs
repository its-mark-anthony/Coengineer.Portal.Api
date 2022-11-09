using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectClientContractCreateDtoValidator : AbstractValidator<ProjectClientContractCreateDto>
    {
        public ProjectClientContractCreateDtoValidator()
        {
            RuleFor(x => x.ReferenceNo).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.ContractDate).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.Status).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.RetentionType).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.LiquidatedDamages).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}