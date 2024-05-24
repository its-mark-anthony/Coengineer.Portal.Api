using System;

using FluentValidation;
using NodaTime;

using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectUpdateDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public Instant? StartDate { get; set; }

        public Instant? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        public Guid ClientId { get; set; }

        public ContractModal ContractModal { get; set; }

        public BillingRate? BillingRate { get; set; }

        public BillingType? BillingType { get; set; }

        public decimal? TotalContractValue { get; set; } // Original Contract Value

        public Guid? ProjectManagerId { get; set; }

        public decimal? Cost { get; set; }

        public decimal? Billing { get; set; }

        public decimal? Retention { get; set; }

        public decimal? Variation { get; set; }

        public decimal? ContractValue { get; set; } //Adjusted Contract Value

        public string Abn { get; set; }

        public string TradingAs { get; set; }

        public Guid? PrincipalEngineerId { get; set; }

        public Guid? TsApprovalPathId { get; set; }

        public decimal? InvoiceThreshold { get; set; } = ApiConstants.DefaultInvoiceThreshold;

        public decimal? ProcurementThreshold { get; set; } = ApiConstants.DefaultInvoiceThreshold;

        public ProjectApprovalPathSaveDto ApprovalPath { get; set; }

        public ProjectContactSaveDto ProjectContact { get; set; }
        public ProjectContactSaveDto AccountContact { get; set; }
    }

    public class ProjectUpdateDtoValidator : AbstractValidator<ProjectUpdateDto>
    {
        public ProjectUpdateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Code).NotEmpty();
            RuleFor(x => x.StartDate).NotEmpty().WithMessage("Start Date is Required");
            RuleFor(x => x.EndDate).NotEmpty().WithMessage("End Date is Required")
                .GreaterThanOrEqualTo(x => x.StartDate.Value).WithMessage("End date must be after Start Date")
                .When(x => x.StartDate.HasValue);
            RuleFor(x => x.Status).NotEmpty();
            RuleFor(x => x.ClientId).NotEmpty();
            RuleFor(x => x.ContractModal).NotEmpty();
            RuleFor(x => x.ProjectContact).SetValidator(x => new ProjectContactSaveDtoValidator());
            RuleFor(x => x.AccountContact).SetValidator(x => new ProjectContactSaveDtoValidator());
        }
    }
}
