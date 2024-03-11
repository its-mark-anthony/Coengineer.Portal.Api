using FluentValidation;
using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementContactSaveDto
    {
        public Guid? Id { get; set; }

        public Guid DeliveryId { get; set; } //Reference Deliveries table

        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Instructions { get; set; }

        public AddressSaveDto Address { get; set; }
    }

    public class ProcurementContactSaveDtoValidator : AbstractValidator<ProcurementContactSaveDto>
    {
        public ProcurementContactSaveDtoValidator()
        {
            RuleFor(x => x.DeliveryId).NotEqual(Guid.Empty);
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Address).SetValidator(x => new AddressSaveDtoValidator());
        }
    }
}