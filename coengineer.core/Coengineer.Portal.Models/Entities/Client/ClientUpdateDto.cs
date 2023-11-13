using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ClientUpdateDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public AddressSaveDto Address { get; set; }
    }

    public class ClientUpdateDtoValidator : AbstractValidator<ClientUpdateDto>
    {
        public ClientUpdateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Address).SetValidator(x => new AddressSaveDtoValidator());
        }
    }
}
