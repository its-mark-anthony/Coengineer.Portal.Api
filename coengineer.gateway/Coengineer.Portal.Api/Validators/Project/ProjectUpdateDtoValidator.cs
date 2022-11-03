using Coengineer.Portal.Models;
using FluentValidation;

namespace Coengineer.Portal.Api
{
    public class ProjectUpdateDtoValidator : AbstractValidator<ProjectUpdateDto>
    {
        public ProjectUpdateDtoValidator()
        {
            RuleFor(x => x.StartDate).NotNull().WithMessage("Start Date is Required");
            RuleFor(x => x.EndDate).NotNull().WithMessage("End Date is Required")
                .GreaterThan(x => x.StartDate.Value).WithMessage("End date must be after Start Date")
                .When(x => x.StartDate.HasValue);
        }
    }
}