using System;
using System.ComponentModel;
using Coengineer.Portal.Shared;
using FluentValidation;

using NodaTime;

namespace Coengineer.Portal.Models
{
    public class ProjectCloneDto
    {
        public string Name { get; set; }

        [DefaultValue(null)]
        public string Code { get; set; }

        [DefaultValue(null)]
        public string Description { get; set; }

        [DefaultValue(null)]
        public Instant? StartDate { get; set; }

        [DefaultValue(null)]
        public Instant? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        public ContractModal ContractModal { get; set; }

        [DefaultValue(null)]
        public Guid? ClientId { get; set; }

        [DefaultValue(Shared.BillingRate.None)]
        public BillingRate? BillingRate { get; set; }
    }

    public class ProjectCloneDtoValidator : AbstractValidator<ProjectCloneDto>
    {
        public ProjectCloneDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.StartDate).NotEmpty().WithMessage("Start Date is Required.");
            RuleFor(x => x.EndDate).NotEmpty().WithMessage("End Date is Required.")
                .GreaterThanOrEqualTo(x => x.StartDate.Value).WithMessage("End date must be after Start Date.")
                .When(x => x.StartDate.HasValue);
            RuleFor(x => x.Status).NotEmpty();
            RuleFor(x => x.ContractModal).NotEmpty();
        }
    }
}
