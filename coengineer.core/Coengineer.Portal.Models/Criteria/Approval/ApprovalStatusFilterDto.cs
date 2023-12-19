using Coengineer.Portal.Shared;
using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ApprovalStatusFilterDto
    {
        public EntityType EntityType { get; set; }
    }

    public class ApprovalStatusFilterDtoValidator : AbstractValidator<ApprovalStatusFilterDto>
    {
        public ApprovalStatusFilterDtoValidator()
        {
            RuleFor(a => a.EntityType).NotEmpty().NotNull().NotEqual(EntityType.None)
                .WithMessage("Entity Type is required.");
        }
    }
}
