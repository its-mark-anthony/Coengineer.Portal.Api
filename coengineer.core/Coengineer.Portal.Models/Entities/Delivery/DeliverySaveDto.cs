using System;

using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class DeliverySaveDto
    {
        public Guid? Id { get; set; }

        public Guid? ContactUserId { get; set; }

        public string ContactUserName { get; set; }

        public string ContactPhone { get; set; }

        public string Instructions { get; set; }

        public AddressSaveDto Address { get; set; }
    }

    public class DeliverySaveDtoValidator : AbstractValidator<DeliverySaveDto>
    {
        public DeliverySaveDtoValidator()
        {
            RuleFor(x => x.Address).SetValidator(x => new AddressSaveDtoValidator());
        }
    }
}
