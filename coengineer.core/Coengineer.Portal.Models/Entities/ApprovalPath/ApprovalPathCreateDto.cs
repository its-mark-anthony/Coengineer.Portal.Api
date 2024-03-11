using FluentValidation;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathCreateDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public IEnumerable<ApprovalPathItemCreateDto> ApprovalPathItems { get; set; }
    }
    public class ApprovalPathCreateDtoValidator : AbstractValidator<ApprovalPathCreateDto>
    {
        public ApprovalPathCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Description).NotEmpty();
            RuleFor(x => x.ApprovalPathItems).NotEmpty();
            RuleForEach(x => x.ApprovalPathItems).SetValidator(x => new ApprovalPathItemCreateDtoValidator());
        }
    }
}
