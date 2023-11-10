using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectClientContractCreateDtoValidator : AbstractValidator<ProjectClientContractCreateDto>
    {
        public ProjectClientContractCreateDtoValidator()
        {
            RuleFor(x => x.ReferenceNo).NotEmpty();
            RuleFor(x => x.ContractDate).NotEmpty();
            RuleFor(x => x.ContractValue).NotEmpty();
            RuleFor(x => x.Status).NotEmpty();
            RuleFor(x => x.RetentionType).NotNull();
            RuleFor(x => x.LiquidatedDamages).NotNull();
        }
    }
}