using System;

using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectContactSaveDto
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public string Email { get; set; }
        public string PhoneNumber1 { get; set; }
        public string PhoneNumber2 { get; set; }
    }

    public class ProjectContactSaveDtoValidator : AbstractValidator<ProjectContactSaveDto>
    {
        public ProjectContactSaveDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
        }
    }
}