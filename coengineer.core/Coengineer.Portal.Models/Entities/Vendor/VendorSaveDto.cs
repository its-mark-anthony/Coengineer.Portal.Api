using FluentValidation;
using System;

namespace Coengineer.Portal.Models
{
    public class VendorSaveDto
    {
        public Guid? Id { get; set; }

        public Guid? ClientId { get; set; }

        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public AddressSaveDto Address { get; set; }

    }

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
