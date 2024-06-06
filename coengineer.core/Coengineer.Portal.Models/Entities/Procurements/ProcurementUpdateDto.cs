using Coengineer.Portal.Shared;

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

        public Guid CurrencyId { get; set; }

        public UnitOfMeasurementType? UnitOfMeasurement { get; set; }

        public IEnumerable<Guid> RequestorUserIds { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }

        public ProcurementVendorSaveDto ProcurementVendorDetails { get; set; }

        public IEnumerable<ProcurementLineItemSaveDto> LineItems { get; set; }

        public ProcurementContactSaveDto ProcurementContactDetails { get; set; }
    }

    public class ProcurementUpdateDtoValidator : AbstractValidator<ProcurementUpdateDto>
    {
        public ProcurementUpdateDtoValidator()
        {
            RuleFor(x => x.OrderDate).NotEmpty();
            RuleFor(x => x.DeliveryDate).NotEmpty()
                .GreaterThanOrEqualTo(x => x.OrderDate).WithMessage("Delivery Date must be after Order Date.");
            RuleFor(x => x.ProcurementVendorDetails).SetValidator(new ProcurementVendorSaveDtoValidator());
            RuleFor(x => x.ProcurementContactDetails).SetValidator(new ProcurementContactSaveDtoValidator());
            RuleForEach(x => x.LineItems).SetValidator(new ProcurementLineItemSaveDtoValidator());
            RuleFor(x => x.CurrencyId).NotEmpty().NotEqual(Guid.Empty);
        }
    }
}
