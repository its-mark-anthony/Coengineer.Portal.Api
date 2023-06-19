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
            RuleFor(x => x.Street).NotEmpty();
            RuleFor(x => x.City).NotEmpty();
            RuleFor(x => x.Country).NotEmpty();
        }
    }
}
