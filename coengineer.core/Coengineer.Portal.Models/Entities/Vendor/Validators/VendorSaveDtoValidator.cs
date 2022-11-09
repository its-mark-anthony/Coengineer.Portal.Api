using Coengineer.Portal.Shared;
using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class VendorSaveDtoValidator : AbstractValidator<VendorSaveDto>
    {
        public VendorSaveDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.SupplierReference).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.Address).NotNull().WithMessage("Address details is required.");
        }
    }
}