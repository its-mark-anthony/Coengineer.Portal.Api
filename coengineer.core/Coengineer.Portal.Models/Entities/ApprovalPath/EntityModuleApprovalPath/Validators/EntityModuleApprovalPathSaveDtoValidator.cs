using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class EntityModuleApprovalPathSaveDtoValidator : AbstractValidator<EntityModuleApprovalPathSaveDto>
    {
        public EntityModuleApprovalPathSaveDtoValidator()
        {
            RuleFor(x => x.EntityId).NotNull();
            RuleFor(x => x.EntityType).NotNull();
            RuleFor(x => x.ApprovalPathId).NotNull();
            RuleFor(x => x.TargetEntityType).NotNull();
        }
    }
}