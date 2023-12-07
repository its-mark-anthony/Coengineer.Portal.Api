using FluentValidation;
using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementVendorSaveDto
    {
        public Guid? Id { get; set; }

        public Guid VendorId { get; set; } //Reference Vendor table

        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public AddressSaveDto Address { get; set; }
    }

    public class ProcurementVendorSaveDtoValidator : AbstractValidator<ProcurementVendorSaveDto>
    {
        public ProcurementVendorSaveDtoValidator()
        {
            RuleFor(x => x.VendorId).NotEqual(Guid.Empty);
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.SupplierReference).NotEmpty();
            RuleFor(x => x.Address).SetValidator(x => new AddressSaveDtoValidator());
        }
    }
}