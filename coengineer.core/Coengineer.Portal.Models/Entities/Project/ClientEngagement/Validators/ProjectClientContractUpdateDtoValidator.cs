using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectClientContractUpdateDtoValidator : AbstractValidator<ProjectClientContractUpdateDto>
    {
        public ProjectClientContractUpdateDtoValidator()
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