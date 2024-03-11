using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectCreateDto : ProjectUpdateDto
    {

    }

    public class ProjectCreateDtoValidator : AbstractValidator<ProjectCreateDto>
    {
        public ProjectCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Code).NotEmpty();
            RuleFor(x => x.StartDate).NotEmpty().WithMessage("Start Date is Required");
            RuleFor(x => x.EndDate).NotEmpty().WithMessage("End Date is Required")
                .GreaterThanOrEqualTo(x => x.StartDate.Value).WithMessage("End date must be after Start Date")
                .When(x => x.StartDate.HasValue);
            RuleFor(x => x.Status).NotEmpty();
            RuleFor(x => x.ContractModal).NotEmpty();
            RuleFor(x => x.ProjectContact).SetValidator(x => new ProjectContactSaveDtoValidator());
            RuleFor(x => x.AccountContact).SetValidator(x => new ProjectContactSaveDtoValidator());
        }
    }
}
