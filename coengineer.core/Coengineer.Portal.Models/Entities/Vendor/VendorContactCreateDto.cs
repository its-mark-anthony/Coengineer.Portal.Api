using Coengineer.Portal.Shared;
using System.Collections.Generic;
using System;

using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class VendorContactCreateDto
    {
        public string Name { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }
    }

    public class VendorContactCreateDtoValidator : AbstractValidator<VendorContactCreateDto>
    {
        public VendorContactCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }
}
