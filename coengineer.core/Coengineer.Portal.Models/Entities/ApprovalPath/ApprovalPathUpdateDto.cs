using FluentValidation;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathUpdateDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public IEnumerable<ApprovalPathItemCreateDto> ApprovalPathItems { get; set; }
    }

    public class ApprovalPathUpdateDtoValidator : AbstractValidator<ApprovalPathUpdateDto>
    {
        public ApprovalPathUpdateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Description).NotEmpty();
            RuleFor(x => x.ApprovalPathItems).NotEmpty();
        }
    }
}
