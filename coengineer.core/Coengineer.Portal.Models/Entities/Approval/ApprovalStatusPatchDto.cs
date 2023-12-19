using Coengineer.Portal.Shared;
using FluentValidation;
using System;

namespace Coengineer.Portal.Models
{
    public class ApprovalStatusPatchDto : IPatchable
    {
        public Guid ApproverSubStatusId { get; set; }
        public EntityType EntityType { get; set; } // Timesheet, Timeoff, Procurement, Invoice ....
    }

    public class ApprovalStatusPatchDtoValidator : AbstractValidator<ApprovalStatusPatchDto>
    {
        public ApprovalStatusPatchDtoValidator()
        {
            RuleFor(a => a.EntityType).NotEmpty().NotNull().NotEqual(EntityType.None)
                .WithMessage("Target Entity Type is required.");
            RuleFor(a => a.ApproverSubStatusId).NotEmpty().NotNull().NotEqual(Guid.Empty)
                .WithMessage("Approver SubStatus Id is required.");
        }
    }
}
