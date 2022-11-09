using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class EntityModuleApprovalPathSaveDtoValidator : AbstractValidator<EntityModuleApprovalPathSaveDto>
    {
        public EntityModuleApprovalPathSaveDtoValidator()
        {
            RuleFor(x => x.EntityId).NotNull().WithMessage("Cannot be blank.");
            RuleFor(x => x.EntityType).NotNull().WithMessage("Cannot be blank.");
            RuleFor(x => x.ApprovalPathId).NotNull().WithMessage("Cannot be blank.");
            RuleFor(x => x.TargetEntityType).NotNull().WithMessage("Cannot be blank.");
        }
    }
}