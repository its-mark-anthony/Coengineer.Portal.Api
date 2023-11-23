using Coengineer.Portal.Shared;
using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProcurementLineItemPatchStatusDto
    {
        public DeliveryStatus Status { get; set; }
    }

    public class ProcurementLineItemPatchStatusDtoValidator : AbstractValidator<ProcurementLineItemPatchStatusDto>
    {
        public ProcurementLineItemPatchStatusDtoValidator()
        {
            RuleFor(x => x.Status)
                .NotEmpty()
                .NotEqual(DeliveryStatus.None);
        }
    }
}
