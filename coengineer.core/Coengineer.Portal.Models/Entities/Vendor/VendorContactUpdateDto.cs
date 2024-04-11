using System;

using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class VendorContactUpdateDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }
    }

    public class VendorContactUpdateDtoValidator : AbstractValidator<VendorContactUpdateDto>
    {
        public VendorContactUpdateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }
}
