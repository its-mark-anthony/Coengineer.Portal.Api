using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ClientCreateDto : ClientUpdateDto
    {

    }

    public class ClientCreateDtoValidator : AbstractValidator<ClientCreateDto>
    {
        public ClientCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Address).SetValidator(x => new AddressSaveDtoValidator());
        }
    }
}
