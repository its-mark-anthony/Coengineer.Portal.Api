using FluentValidation;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemUpdateDto
    {
        public Guid ApproverId { get; set; }

        public IEnumerable<string> SubStatuses { get; set; }
    }

    public class ApprovalPathItemUpdateDtoValidator : AbstractValidator<ApprovalPathItemUpdateDto>
    {
        public ApprovalPathItemUpdateDtoValidator()
        {
            RuleFor(x => x.ApproverId).NotEmpty();
        }
    }
}
