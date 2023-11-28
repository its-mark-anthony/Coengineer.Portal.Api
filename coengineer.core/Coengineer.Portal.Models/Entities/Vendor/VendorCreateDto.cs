using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class VendorCreateDto
    {
        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public AddressSaveDto Address { get; set; }

    }

    public class VendorCreateDtoValidator : AbstractValidator<VendorCreateDto>
    {
        public VendorCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.SupplierReference).NotEmpty();
            RuleFor(x => x.Address).SetValidator(x => new AddressSaveDtoValidator());
        }
    }
}
