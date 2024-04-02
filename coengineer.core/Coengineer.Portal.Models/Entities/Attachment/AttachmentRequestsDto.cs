using System.Collections.Generic;

using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class AttachmentRequestsDto
    {
        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }

    public class AttachmentRequestsDtoValidator : AbstractValidator<AttachmentRequestsDto>
    {
        public AttachmentRequestsDtoValidator()
        {
            RuleFor(x => x.Attachments).NotEmpty().NotNull();
        }
    }
}
