using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectPatchDtoValidator : AbstractValidator<ProjectPatchDto>
    {
        public ProjectPatchDtoValidator()
        {
            RuleFor(x => x.StartDate).NotEmpty().WithMessage("Start Date is Required");
            RuleFor(x => x.EndDate).NotEmpty().WithMessage("End Date is Required")
                .GreaterThanOrEqualTo(x => x.StartDate.Value).WithMessage("End date must be after Start Date")
                .When(x => x.StartDate.HasValue);
        }
    }
}