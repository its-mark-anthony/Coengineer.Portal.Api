using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectCreateDtoValidator : AbstractValidator<ProjectCreateDto>
    {
        public ProjectCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.Code).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.StartDate).NotEmpty().WithMessage("Start Date is Required");
            RuleFor(x => x.EndDate).NotEmpty().WithMessage("End Date is Required")
                .GreaterThanOrEqualTo(x => x.StartDate.Value).WithMessage("End date must be after Start Date")
                .When(x => x.StartDate.HasValue);
            RuleFor(x => x.Status).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.CompanyId).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.ContractModal).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}