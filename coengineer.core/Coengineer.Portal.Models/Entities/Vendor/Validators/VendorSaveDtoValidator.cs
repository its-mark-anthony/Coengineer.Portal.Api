using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class VendorSaveDtoValidator : AbstractValidator<VendorSaveDto>
    {
        public VendorSaveDtoValidator()
        {
            When(v => !v.Id.HasValue, () =>
            {
                RuleFor(x => x.Name).NotEmpty();
                RuleFor(x => x.SupplierReference).NotEmpty();
                RuleFor(x => x.Address).SetValidator(x => new AddressSaveDtoValidator());
            });
        }
    }
}