using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class DeliveryCreateDto
    {
        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public AddressSaveDto Address { get; set; }

    }

    public class DeliveryCreateDtoValidator : AbstractValidator<DeliveryCreateDto>
    {
        public DeliveryCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Address).SetValidator(x => new AddressSaveDtoValidator());
        }
    }
}
