using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectClientContractCreateDtoValidator : AbstractValidator<ProjectClientContractCreateDto>
    {
        public ProjectClientContractCreateDtoValidator()
        {
            RuleFor(x => x.ReferenceNo).NotEmpty();
            RuleFor(x => x.ContractDate).NotEmpty();
            RuleFor(x => x.Status).NotEmpty();
            RuleFor(x => x.RetentionType).NotEmpty();
            RuleFor(x => x.LiquidatedDamages).NotEmpty();
        }
    }
}