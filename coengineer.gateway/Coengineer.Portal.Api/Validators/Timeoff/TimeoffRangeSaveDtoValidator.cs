using Coengineer.Portal.Models;
using FluentValidation;

namespace Coengineer.Portal.Api
{
    public class TimeoffRangeSaveDtoValidator : AbstractValidator<TimeoffRangeSaveDto>
    {
        public TimeoffRangeSaveDtoValidator()
        {
            RuleFor(x => x.StartDate).NotNull().WithMessage("Start Date is Required");
            RuleFor(x => x.EndDate).NotNull().WithMessage("End Date is Required")
                .GreaterThan(x => x.StartDate).WithMessage("End date must be after Start Date");
        }
    }
}