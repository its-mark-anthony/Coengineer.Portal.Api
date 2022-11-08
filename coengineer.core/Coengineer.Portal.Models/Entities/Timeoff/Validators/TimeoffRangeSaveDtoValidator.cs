using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class TimeoffRangeSaveDtoValidator : AbstractValidator<TimeoffRangeSaveDto>
    {
        public TimeoffRangeSaveDtoValidator()
        {
            RuleFor(x => x.StartDate).NotEmpty().WithMessage("Start Date is Required");
            RuleFor(x => x.EndDate).NotEmpty().WithMessage("End Date is Required.")
                .GreaterThanOrEqualTo(x => x.StartDate).WithMessage("End date must be after Start Date.");
            RuleFor(x => x.Type).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.Range).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}