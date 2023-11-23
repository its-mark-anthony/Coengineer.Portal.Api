using FluentValidation;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProcurementUpdateDto : JobReferenceDto
    {
        public bool? IsApplyGst { get; set; }

        public DateOnly OrderDate { get; set; }

        public DateOnly DeliveryDate { get; set; }

        public string Description { get; set; }

        public IEnumerable<string> RequestorEmails { get; set; }

        public DeliverySaveDto Delivery { get; set; }

        public VendorSaveDto Vendor { get; set; }

        public IEnumerable<ProcurementLineItemSaveDto> LineItems { get; set; }
    }

    public class ProcurementUpdateDtoValidator : AbstractValidator<ProcurementUpdateDto>
    {
        public ProcurementUpdateDtoValidator()
        {
            RuleFor(x => x.OrderDate).NotEmpty();
            RuleFor(x => x.DeliveryDate).NotEmpty()
                .GreaterThanOrEqualTo(x => x.OrderDate).WithMessage("Delivery Date must be after Order Date.");
            RuleFor(x => x.Vendor).SetValidator(new VendorSaveDtoValidator());
            RuleFor(x => x.Delivery).SetValidator(new DeliverySaveDtoValidator());
            RuleForEach(x => x.LineItems).SetValidator(new ProcurementLineItemSaveDtoValidator());
        }
    }
}
