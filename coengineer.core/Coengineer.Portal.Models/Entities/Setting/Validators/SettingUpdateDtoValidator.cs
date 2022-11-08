using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class SettingUpdateDtoValidator : AbstractValidator<SettingUpdateDto>
    {
        public SettingUpdateDtoValidator()
        {
            RuleFor(x => x.Value).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}