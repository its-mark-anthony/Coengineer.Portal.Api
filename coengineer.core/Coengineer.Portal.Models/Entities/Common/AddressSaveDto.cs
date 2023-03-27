using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class AddressSaveDto
    {
        public string Street { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string PostalCode { get; set; }

        public string Country { get; set; }
    }

    public class AddressSaveDtoValidator : AbstractValidator<AddressSaveDto>
    {
        public AddressSaveDtoValidator()
        {
            RuleFor(x => x.Street).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.City).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.State).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.Country).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}
