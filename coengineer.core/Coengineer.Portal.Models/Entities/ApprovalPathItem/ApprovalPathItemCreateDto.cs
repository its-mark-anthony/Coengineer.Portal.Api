using FluentValidation;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemCreateDto
    {
        public Guid ApproverId { get; set; }
        public IEnumerable<string> SubStatuses { get; set; }
    }

    public class ApprovalPathItemCreateDtoValidator : AbstractValidator<ApprovalPathItemCreateDto>
    {
        public ApprovalPathItemCreateDtoValidator()
        {
            RuleFor(x => x.ApproverId).NotEmpty();
        }
    }
}
